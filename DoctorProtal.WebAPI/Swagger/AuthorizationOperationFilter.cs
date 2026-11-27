using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace DoctorPortal.WebAPI.Swagger
{
    /// <summary>
    /// Adds the Bearer security requirement only to operations that really
    /// require authorization. The public document therefore never advertises
    /// a token that its endpoints do not accept.
    /// </summary>
    public sealed class AuthorizationOperationFilter : IOperationFilter
    {
        private const string SchemeName = "Bearer";

        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;

            var requiresAuthorization =
                metadata.OfType<IAuthorizeData>().Any() &&
                !metadata.OfType<IAllowAnonymous>().Any();

            if (!requiresAuthorization)
                return;

            operation.Security ??= new List<OpenApiSecurityRequirement>();

            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(SchemeName, context.Document)] = new List<string>()
            });
        }
    }
}
