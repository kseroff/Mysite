using Microsoft.AspNetCore.Mvc;
using MySite.Core.Services;
using MySite.Core.ViewModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace MySite.Web.Controllers
{
[Route("[controller]")]
public class AccountController: Controller
{
private readonly ILogger<UsersService> _logger;
private readonly IUserManager _userManager;

public AccountController(ILogger<UsersService> logger,IUserManager userManager) { 
    _logger = logger;
    _userManager = userManager;
}

[ApiExplorerSettings(IgnoreApi = true)]
public IActionResult Index(){
   //HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");
   return File("/Login.html", "text/html");
} 

[HttpPost]
[Route("Login")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
        
public async Task<IActionResult> Login([FromForm]LoginModel model)
{
    HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");

    var user = await _userManager.FindByNameAsync(model.UserName);
    var result = await _userManager.Login(model);
    if (user != null && result){
        await Authenticate(model.UserName); 
        var roles = await _userManager.GetRolesAsync(user.Id);

        if (roles.Contains("admin"))
            return RedirectToAction("Index", "Admin");
        else
            return RedirectToAction("Index", "User");
    }
    else
        ModelState.AddModelError("", "Некорректные логин и(или) пароль");
    return Content("Ошибка");
}

[HttpPost]
[Route("Register")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public async Task<IActionResult> Register([FromForm] RegisterModel model)
{
    HttpContext.Response.Headers.Add("Access-Control-Allow-Origin", "*");

    if (ModelState.IsValid)
    {
        var result = await _userManager.Register(model);
        if (result){
            await Authenticate(model.UserName);
            return RedirectToAction("Index", "User");
        }
        else
            ModelState.AddModelError("", "Некорректные данные для регистрации");
    }

    return BadRequest(ModelState);
}

private async Task Authenticate(string UserName)
{
// создаем один claim
    var claims = new List<Claim>
    {
        new Claim(ClaimsIdentity.DefaultNameClaimType, UserName)
    };
    // создаем объект ClaimsIdentity
    ClaimsIdentity id = new ClaimsIdentity(claims, "ApplicationCookie", ClaimsIdentity.DefaultNameClaimType, ClaimsIdentity.DefaultRoleClaimType);
            
    var authProperties = new AuthenticationProperties
        {
        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(1), // время жизни куки (1 day)
        IsPersistent = true, // сохранять куки после закрытия браузера
        AllowRefresh = true // разрешить обновление куки
        };
            
    // установка аутентификационных куки
    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(id), authProperties);
}


[HttpPost]
[Route("logout")]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
public async Task<IActionResult> Logout()
{
    // Удаление аутентификационных куки пользователя
    await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

    // Перенаправление пользователя на страницу входа или на другую страницу
    return RedirectToAction("Index", "Account");
}
}
}