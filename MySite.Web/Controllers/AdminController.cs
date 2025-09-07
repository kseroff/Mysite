using Microsoft.AspNetCore.Mvc;
using MySite.Core.Services;
using MySite.Core.ViewModel;
using MySite.Web.Attributes;
using MySite.Core.Models.Database;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
namespace MySite.Web.Controllers
{
[RoleAuthorization("admin")]
[ApiController]
[Route("api/[controller]")]
public class AdminController: Controller
{
private readonly ILogger<UsersService> _logger;
private readonly IUserManager _userManager;
private ApplicationContext _context;

public AdminController(ILogger<UsersService> logger, IUserManager userManager, ApplicationContext context) { 
    _logger = logger;
    _userManager = userManager;
    _context = context;
}

    [ApiExplorerSettings(IgnoreApi = true)]
    public IActionResult Index()
    {
       //return Content("ты админ");
       //return File("/users.html", "text/html");
       return View();
    }
 
[HttpPost]
[Route("deleteUser")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public async Task<IActionResult> DeleteUser(string userName)
{
    HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");

    var result = await _userManager.DeleteUser(userName);
    if (result)
        return Ok("User deleted successfully.");
    else
        return NotFound("User not found.");
}

[HttpGet]
[Route("AllUsersInfo")]
public async Task<IActionResult> GetAllUsersInfo()
{
    HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");

    var allUsers = _context.Users.ToList();
    if (allUsers == null || !allUsers.Any())
        return NotFound("No users found");

    var usersInfo = new List<object>();
    foreach (var user in allUsers)
    {
        var userInfo = await _userManager.GetUserInfo(user.UserName);
        if (userInfo != null)
        {
            usersInfo.Add(userInfo);
        }
    }

    return Ok(usersInfo);
}

}
}