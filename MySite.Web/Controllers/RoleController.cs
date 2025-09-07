using Microsoft.AspNetCore.Mvc;
using MySite.Core.Services;
using MySite.Core.ViewModel;
using MySite.Web.Attributes;
using MySite.Core.Models.Database;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
namespace MySite.Web.Controllers
{
[RoleAuthorization("admin")]
[ApiController]
[Route("api/[controller]")]
public class RoleController: Controller
{
private readonly ILogger<UsersService> _logger;
private readonly IUserManager _userManager;

public RoleController(ILogger<UsersService> logger, IUserManager userManager) { 
    _logger = logger;
    _userManager = userManager;
}

[ApiExplorerSettings(IgnoreApi = true)]
[HttpGet]
[Route("EditRole")]
public IActionResult EditRole(string userId)
{
    if (string.IsNullOrEmpty(userId))
        return BadRequest();

    ViewData["UserId"] = userId;
    return View("EditRole");
}

[ApiExplorerSettings(IgnoreApi = true)]
[HttpGet]
public IActionResult Index()
{
    return View();
}

[ApiExplorerSettings(IgnoreApi = true)]
[HttpGet]
[Route("CreateRole")]
public IActionResult CreateRole()
{
    return View("CreateRole");
}
 
[HttpPost("addRole/{roleName}")]
public async Task<IActionResult> AddRoleAsync(string roleName)
{
    HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");
    if (string.IsNullOrEmpty(roleName))
        return BadRequest();

    var result = await _userManager.AddRoleAsync(roleName);
    if (result)
        return Ok();
    else
        return Conflict("Role already exists.");
}

[HttpGet("allRoles")]
public async Task<IActionResult> GetAllRoles()
{
    var roles = await _userManager.GetAllRolesAsync();
    return Ok(roles);
}

[HttpPost("removeRole/{roleName}")]
public async Task<IActionResult> RemoveRoleAsync(string roleName)
{
    HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");
    var result = await _userManager.RemoveRoleAsync(roleName);
    if (result)
        return Ok();
    else
        return NotFound("Role not found or cannot be deleted.");
}

[HttpGet("userRoles/{userId}")]
public async Task<IActionResult> GetUserRolesAsync(string userId)
{
    HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");
     var userRoles = await _userManager.GetRolesAsync(userId);
      return Ok(userRoles);
}

[HttpPost("editUserRoles")]
public async Task<IActionResult> EditUserRolesAsync(EditUserRolesModel model)
{
    HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");
    var result = await _userManager.EditUserRolesAsync(model);
    if (result)
        return Ok();
    else
        return BadRequest("Failed to edit user roles.");
}

}
}