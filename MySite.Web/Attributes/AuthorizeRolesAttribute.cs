using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Linq;
using System.Threading.Tasks;
using MySite.Core.Services;

namespace MySite.Web.Attributes
{
    public class RoleAuthorizationAttribute : TypeFilterAttribute
    {
        public RoleAuthorizationAttribute(string role) : base(typeof(RoleAuthorizationFilter))
        {
            Arguments = new object[] { role };
        }
    }

    public class RoleAuthorizationFilter : IAsyncAuthorizationFilter
    {
        private readonly IUserManager _userManager;
        private readonly string _role;

        public RoleAuthorizationFilter(IUserManager userManager, string role)
        {
            _userManager = userManager;
            _role = role;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            var userManager = context.HttpContext.RequestServices.GetRequiredService<IUserManager>();

            // Получаем имя пользователя из контекста аутентификации
            var userName = context.HttpContext.User.Identity.Name;
            var user = await _userManager.FindByNameAsync(userName); 

            if (string.IsNullOrEmpty(userName))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            // Проверяем, имеет ли пользователь требуемую роль
            var userRoles = await userManager.GetRolesAsync(user.Id);
            if (!userRoles.Contains(_role))
            {
                context.Result = new ForbidResult();
                return;
            }
        }
    }
}
