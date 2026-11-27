using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Entities.Users;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;
using DoctorPortal.Infrastructure.Repositories;
using DoctorPortal.WebAPI.Middleware;
using DoctorPortal.WebAPI.Services;
using DoctorPortal.WebAPI.Swagger;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

using System.Text;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpContextAccessor();

#region JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"];

// HMAC-SHA256 needs a 256-bit key; failing here beats failing on every request.
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32)
{
    throw new InvalidOperationException(
        "Jwt:Key is missing or shorter than 32 bytes. Configure it in appsettings "
        + "or through the Jwt__Key environment variable.");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)
            )
        };
    });
#endregion

#region Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole(Roles.Admin));
});
#endregion

#region Rate limiting
// Only the login endpoint opts in ([EnableRateLimiting("login")]); the rest
// of the API is unlimited.
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("login", context =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});
#endregion

#region Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(SwaggerDocNames.Public, new OpenApiInfo
    {
        Title = "DoctorPortal Public API",
        Version = "v1",
        Description = "Read-only content consumed by the public Angular website. "
                    + "No authentication is required."
    });

    options.SwaggerDoc(SwaggerDocNames.Admin, new OpenApiInfo
    {
        Title = "DoctorPortal Admin API",
        Version = "v1",
        Description = "Content management and user administration. "
                    + "Every endpoint except /api/login requires an admin JWT."
    });

    // Controllers declare their document explicitly with
    // [ApiExplorerSettings(GroupName = ...)]; anything left ungrouped is
    // published in neither document instead of leaking into one of them.
    options.DocInclusionPredicate((documentName, apiDescription) =>
        !string.IsNullOrEmpty(apiDescription.GroupName) &&
        string.Equals(apiDescription.GroupName, documentName, StringComparison.Ordinal));

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: Bearer eyJhbGciOiJIUzI1NiIs...",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    options.OperationFilter<AuthorizationOperationFilter>();
    options.DocumentFilter<AdminOnlySecuritySchemeFilter>();
});
#endregion

#region DI
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.AddScoped<IFileStorageService, FileStorageService>();
builder.Services.AddScoped<IMediaUrlResolver, MediaUrlResolver>();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IDoctorPortalRepository, DoctorPortalRepository>();
builder.Services.AddScoped<IDoctorPortalService, DoctorPortalService>();

builder.Services.AddScoped<IBlogRepository, BlogRepository>();
builder.Services.AddScoped<IBlogService, BlogService>();

builder.Services.AddScoped<ISiteBannerRepository, SiteBannerRepository>();
builder.Services.AddScoped<ISiteBannerService, SiteBannerService>();

builder.Services.AddScoped<IServiceRepository, ServiceRepository>();
builder.Services.AddScoped<IServiceService, ServiceService>();

builder.Services.AddScoped<IEyeCareTipRepository, EyeCareTipRepository>();
builder.Services.AddScoped<IEyeCareTipService, EyeCareTipService>();

builder.Services.AddScoped<IGalleryRepository, GalleryRepository>();
builder.Services.AddScoped<IGalleryService, GalleryService>();

builder.Services.AddScoped<IFooterRepository, FooterRepository>();
builder.Services.AddScoped<IFooterService, FooterService>();

// The footer aggregate edits its child collections through the generic repository.
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
#endregion

#region DbContext
// Production keeps using ConnectionStrings:Production (unchanged). Development
// now uses the Development string it already ships with; before this the app
// read the empty Production string in every environment, so each query failed
// with "The ConnectionString property has not been initialized".
var connectionStringName = builder.Environment.IsDevelopment() ? "Development" : "Production";
var connectionString = builder.Configuration.GetConnectionString(connectionStringName);

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        $"ConnectionStrings:{connectionStringName} is not configured. Set it in appsettings "
        + $"or through the ConnectionStrings__{connectionStringName} environment variable.");
}

builder.Services.AddDbContext<DoctorPortalDBContext>(options =>
{
    options.UseSqlServer(connectionString);
});
#endregion

#region CORS
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[]
    {
        "http://localhost:4200",
        "https://www.dr-haghparast.ir",
        "http://www.dr-haghparast.ir",
        "https://haghparast.ir",
        "http://haghparast.ir"
    };

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendCorsPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});
#endregion

var app = builder.Build();

#region Pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseSwagger();

app.UseSwaggerUI(c =>
{
    c.RoutePrefix = "swagger";
    c.DocumentTitle = "DoctorPortal API";
    c.SwaggerEndpoint($"/swagger/{SwaggerDocNames.Public}/swagger.json", "DoctorPortal Public API");
    c.SwaggerEndpoint($"/swagger/{SwaggerDocNames.Admin}/swagger.json", "DoctorPortal Admin API");
});

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto
});

app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("FrontendCorsPolicy");

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("index.html");
#endregion

app.Run();
