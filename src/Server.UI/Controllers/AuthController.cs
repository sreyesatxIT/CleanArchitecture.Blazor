using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using CleanArchitecture.Blazor.Application.ATXModels.Login;


namespace CleanArchitecture.Blazor.Server.UI.Controllers;

[ApiController]
[Microsoft.AspNetCore.Mvc.Route("api/auth")]
[AllowAnonymous]
public class AuthController : Controller
{
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AuthController(SignInManager<ApplicationUser> signInManager)
    {
        _signInManager = signInManager;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _signInManager.PasswordSignInAsync(
            request.UserName,
            request.Password,
            request.RememberMe,
            true);

        if (!result.Succeeded)
            return Unauthorized();

        return Ok(new
        {
            redirectUrl = "/"
        });
    }
}