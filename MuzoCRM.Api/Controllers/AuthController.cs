
using Microsoft.AspNetCore.Mvc;
using MuzoCRM.Application.Services.Auth;

namespace MuzoCRM.WebApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _authService.Login(request, cancellationToken);

            if (user == null)
            {
                return Unauthorized(new { message = "Користувач не знайдений або невірний пароль" });
            }

            return Ok(user);
        }
        catch (ArgumentException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var response = await _authService.Register(request, cancellationToken);
        
        return Ok(response);
    }
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        var response = await _authService.RefreshToken(request.RefreshToken, CancellationToken.None);
        return Ok(response);
    }
}