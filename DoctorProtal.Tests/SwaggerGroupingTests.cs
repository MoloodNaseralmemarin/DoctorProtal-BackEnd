using DoctorPortal.WebAPI.Controllers.Admin;
using DoctorPortal.WebAPI.Controllers.Public;
using DoctorPortal.WebAPI.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace DoctorProtal.Tests
{
    /// <summary>
    /// The Swagger split is declared per controller, so these tests guard the
    /// declaration: a controller without a group would disappear from both
    /// documents, and a public controller in the admin document (or the other
    /// way round) would document the wrong surface.
    /// </summary>
    public class SwaggerGroupingTests
    {
        private static readonly Assembly ApiAssembly = typeof(BlogController).Assembly;

        private static IEnumerable<Type> Controllers => ApiAssembly
            .GetTypes()
            .Where(t => t.IsSubclassOf(typeof(ControllerBase)) && !t.IsAbstract);

        private static string? GroupOf(Type controller)
            => controller.GetCustomAttribute<ApiExplorerSettingsAttribute>()?.GroupName;

        [Fact]
        public void Every_controller_declares_exactly_one_known_swagger_document()
        {
            var controllers = Controllers.ToList();

            Assert.NotEmpty(controllers);

            foreach (var controller in controllers)
            {
                var groups = controller
                    .GetCustomAttributes<ApiExplorerSettingsAttribute>()
                    .Select(a => a.GroupName)
                    .ToList();

                Assert.True(groups.Count == 1,
                    $"{controller.Name} declares {groups.Count} Swagger groups; expected exactly one.");

                Assert.True(groups[0] == SwaggerDocNames.Public || groups[0] == SwaggerDocNames.Admin,
                    $"{controller.Name} is published in the unknown document '{groups[0]}'.");
            }
        }

        [Fact]
        public void Public_area_controllers_are_published_in_the_public_document()
        {
            var controllers = Controllers
                .Where(t => t.Namespace == typeof(BlogController).Namespace)
                .ToList();

            Assert.NotEmpty(controllers);

            Assert.All(controllers,
                c => Assert.Equal(SwaggerDocNames.Public, GroupOf(c)));
        }

        [Fact]
        public void Admin_area_controllers_are_published_in_the_admin_document()
        {
            var controllers = Controllers
                .Where(t => t.Namespace == typeof(UserAdminController).Namespace)
                .ToList();

            Assert.NotEmpty(controllers);

            Assert.All(controllers,
                c => Assert.Equal(SwaggerDocNames.Admin, GroupOf(c)));
        }

        [Fact]
        public void Public_area_controllers_are_anonymous()
        {
            var controllers = Controllers
                .Where(t => t.Namespace == typeof(BlogController).Namespace);

            foreach (var controller in controllers)
            {
                Assert.Empty(controller.GetCustomAttributes<AuthorizeAttribute>());

                Assert.All(
                    controller.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly),
                    action => Assert.Empty(action.GetCustomAttributes<AuthorizeAttribute>()));
            }
        }

        [Fact]
        public void Admin_area_controllers_require_the_admin_role_except_login()
        {
            var controllers = Controllers
                .Where(t => t.Namespace == typeof(UserAdminController).Namespace);

            foreach (var controller in controllers)
            {
                if (controller == typeof(AccountController))
                {
                    // The login endpoint must stay reachable without a token,
                    // otherwise no one could ever obtain one.
                    var login = controller.GetMethod(nameof(AccountController.Login))!;

                    Assert.NotEmpty(login.GetCustomAttributes<AllowAnonymousAttribute>());
                    Assert.Empty(controller.GetCustomAttributes<AuthorizeAttribute>());
                    continue;
                }

                var attributes = controller.GetCustomAttributes<AuthorizeAttribute>().ToList();

                Assert.True(attributes.Count > 0, $"{controller.Name} has no [Authorize].");
                Assert.Contains(attributes,
                    a => string.Equals(a.Roles, "Admin", StringComparison.OrdinalIgnoreCase));
            }
        }
    }
}
