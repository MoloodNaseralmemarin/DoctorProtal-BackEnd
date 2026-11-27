using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace DoctorPortal.WebAPI.Swagger
{
    /// <summary>
    /// Swashbuckle registers security definitions for every document, but the
    /// public API is anonymous. Remove the scheme there so the public document
    /// only describes what its endpoints actually accept.
    /// </summary>
    public sealed class AdminOnlySecuritySchemeFilter : IDocumentFilter
    {
        private const string SchemeName = "Bearer";

        public void Apply(OpenApiDocument document, DocumentFilterContext context)
        {
            if (string.Equals(context.DocumentName, SwaggerDocNames.Admin, StringComparison.Ordinal))
                return;

            document.Components?.SecuritySchemes?.Remove(SchemeName);
        }
    }
}
