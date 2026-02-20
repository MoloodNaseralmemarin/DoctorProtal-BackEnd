using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;
using DoctorPortal.Infrastructure.Repositories;
using DoctorPortal.WebAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;



var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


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

builder.Services.AddScoped<IEyeCareTipRepository,EyeCareTipRepository>();
builder.Services.AddScoped<IEyeCareTipService, EyeCareTipService>();

builder.Services.AddScoped<IFooterRepository, FooterRepository>();
builder.Services.AddScoped<IFooterService, FooterService>();

builder.Services.AddScoped<IJwtService, JwtService>();


#region CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendCorsPolicy", policy =>
    {
        policy.WithOrigins("https://www.dr-haghparast.ir")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

#endregion
builder.Services.AddDbContext<DoctorPortalDBContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("Production");
    options.UseSqlServer(connectionString);
});

#region JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = "DoctorPortal",
        ValidAudience = "DoctorPortal",
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes("SUPER_SECRET_KEY_123456"))
    };
});
builder.Services.Configure<StaticFileOption>(
    builder.Configuration.GetSection("StaticFiles")
);


builder.Services.AddAuthorization();
#endregion

var app = builder.Build();

if (app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "DoctorPortal API V1");
        c.RoutePrefix = "swagger";
    });
}

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("FrontendCorsPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapFallbackToFile("index.html");

app.Run();

