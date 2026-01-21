using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.WebApi.Requests;
using MuzoCRM.WebApi.Services;

namespace MuzoCRM.WebApi.Controllers;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly UserService _userService;

    public UserController(UserService userService)
    {
        _userService = userService;
    }

    // ---------------- Registration ----------------
    [Authorize(Roles = "Admin")]
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var created = await _userService.Register(request);
        if (created == null)
            return BadRequest(new { message = "User already exists" });

        return Ok(created);
    }

    // ---------------- Login ----------------
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var result = await _userService.Login(request.PhoneNumber, request.Password!);

        if (result == null)
            return Unauthorized(new { message = "Invalid credentials" });

        return Ok(result);
    }

    // ---------------- Admin-only endpoints ----------------
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] UserFilter filter) =>
        Ok(await _userService.GetUsers(filter));

    [Authorize(Roles = "Admin")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetUserById(id);
        if (user == null) return NotFound(new { message = $"User with id {id} not found" });
        return Ok(user);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UserRequest request)
    {
        var updated = await _userService.UpdateUser(id, request);
        if (updated == null) return NotFound(new { message = $"User with id {id} not found" });
        return Ok(updated);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _userService.RemoveUser(id);
        if (deleted == null) return NotFound(new { message = $"User with id {id} not found" });
        return Ok(deleted);
    }

    [Authorize]
    [HttpPatch("{id:int}/toggle-activity")]
    public async Task<IActionResult> ToggleActivity(int id, [FromBody] bool isActive)
    {
        int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var currentRole = Enum.Parse<RoleType>(User.FindFirstValue(ClaimTypes.Role) ?? "Employee");

        var updated = await _userService.UpdateActivityWithRoleCheck(id, isActive, currentUserId, currentRole);
        if (updated == null)
            return Forbid(); // недоступно для цієї ролі або не в команді Curator

        return Ok(updated);
    }

    
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var result = await _userService.RefreshToken(request.RefreshToken);

        if (result == null)
            return Unauthorized(new { message = "Invalid refresh token" });

        return Ok(result);
    }
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest request)
    {
        var success = await _userService.Logout(request.RefreshToken);

        if (!success)
            return BadRequest(new { message = "Invalid refresh token" });

        return Ok(new { message = "Logged out successfully" });
    }
    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> Me()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var user = await _userService.GetMe(userId);
        if (user == null)
            return NotFound();

        return Ok(user);
    }
}

