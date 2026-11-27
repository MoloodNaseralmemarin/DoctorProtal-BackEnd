using DoctorPortal.Application.Services;
using DoctorPortal.WebAPI.Controllers.Admin;
using DoctorPortal.WebAPI.Controllers.Public;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Routing;
using System.Reflection;

namespace DoctorProtal.Tests
{
    public class ReadOnlyContractTests
    {
        private static IEnumerable<MethodInfo> Actions(Type controller)
            => controller
                .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(m => !m.IsSpecialName);

        [Fact]
        public void Public_controllers_only_expose_GET_endpoints()
        {
            var publicControllers = new[]
            {
                typeof(BlogController),
                typeof(DoctorProfileController),
                typeof(EyeCareTipsController),
                typeof(FooterController),
                typeof(GalleryController),
                typeof(ServiceController),
                typeof(SiteBannerController)
            };

            foreach (var controller in publicControllers)
            {
                foreach (var action in Actions(controller))
                {
                    var verbs = action.GetCustomAttributes<HttpMethodAttribute>().ToList();

                    Assert.True(verbs.Count > 0,
                        $"{controller.Name}.{action.Name} has no HTTP verb.");

                    Assert.All(verbs, verb => Assert.Equal("GET", verb.HttpMethods.Single()));
                }
            }
        }

        [Fact]
        public void DoctorProfile_admin_has_no_delete_endpoint()
        {
            var actions = Actions(typeof(DoctorProfileAdminController));

            Assert.DoesNotContain(actions,
                a => a.GetCustomAttributes<HttpDeleteAttribute>().Any());
        }

        [Fact]
        public void DoctorProfile_admin_has_no_create_endpoint()
        {
            // The only POST is the image upload; there is no "create profile".
            var posts = Actions(typeof(DoctorProfileAdminController))
                .SelectMany(a => a.GetCustomAttributes<HttpPostAttribute>())
                .ToList();

            Assert.All(posts, post =>
                Assert.Equal("Image", post.Template, ignoreCase: true));
        }

        [Fact]
        public void DoctorProfile_service_exposes_read_and_update_only()
        {
            var methods = typeof(IDoctorPortalService)
                .GetMethods()
                .Select(m => m.Name)
                .ToList();

            Assert.Contains(nameof(IDoctorPortalService.GetProfileAsync), methods);
            Assert.Contains(nameof(IDoctorPortalService.UpdateAsync), methods);

            Assert.DoesNotContain(methods, name =>
                name.Contains("Create", StringComparison.OrdinalIgnoreCase));
            Assert.DoesNotContain(methods, name =>
                name.Contains("Delete", StringComparison.OrdinalIgnoreCase));
        }

        [Fact]
        public void Every_admin_controller_requires_authentication()
        {
            var adminControllers = typeof(BlogController).Assembly
                .GetTypes()
                .Where(t => t.Name.EndsWith("AdminController", StringComparison.Ordinal)
                            && t.IsSubclassOf(typeof(ControllerBase)));

            Assert.NotEmpty(adminControllers);

            foreach (var controller in adminControllers)
            {
                var attributes = controller.GetCustomAttributes()
                    .OfType<Microsoft.AspNetCore.Authorization.AuthorizeAttribute>()
                    .ToList();

                Assert.True(attributes.Count > 0, $"{controller.Name} is not authorized.");
                Assert.Contains(attributes,
                    a => string.Equals(a.Roles, "Admin", StringComparison.OrdinalIgnoreCase));
            }
        }
    }
}
