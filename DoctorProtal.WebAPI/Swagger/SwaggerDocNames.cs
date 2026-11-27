namespace DoctorPortal.WebAPI.Swagger
{
    /// <summary>
    /// Names of the two Swagger documents the API publishes.
    /// Controllers opt into one of them with
    /// <c>[ApiExplorerSettings(GroupName = ...)]</c>; an endpoint without a
    /// group is published in neither document.
    /// </summary>
    public static class SwaggerDocNames
    {
        public const string Public = "public";

        public const string Admin = "admin";
    }
}
