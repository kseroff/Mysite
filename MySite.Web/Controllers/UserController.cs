using Microsoft.AspNetCore.Mvc;
using MySite.Core.Services;
using MySite.Core.Models.Database;
using Microsoft.AspNetCore.Authorization;
namespace MySite.Web.Controllers
{
[Authorize]
[AllowAnonymous]
[Route("[controller]")]
public class UserController: Controller
{
private readonly ILogger<UsersService> _logger;
private readonly IUserManager _userManager;

public UserController(ILogger<UsersService> logger, IUserManager userManager) { 
    _logger = logger;
    _userManager = userManager;
}

    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult Index()
    {
        return Content("ты пользователь");
    }


}
}