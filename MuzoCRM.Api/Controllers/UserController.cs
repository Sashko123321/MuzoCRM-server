using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MuzoCRM.Application.Services.Users;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;


namespace MuzoCRM.WebApi.Controllers;

[ApiController]
[Route("api/users")]
public class UserController : ControllerBase
{
    private readonly UsersService _usersService;
    private readonly IMemoryCache _cache;

    public UserController(UsersService usersService, IMemoryCache cache)
    {
        _usersService = usersService;
        _cache = cache;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] UserFilter filter)
    {
        var users = await _usersService.GetAll(filter, HttpContext.RequestAborted);
        return Ok(users);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _usersService.GetById(id, HttpContext.RequestAborted);
        if (user == null) return NotFound(new { message = $"User with id {id} not found" });
        return Ok(user);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UserRequest request)
    {
        var user = new User
        {
            Id = id,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            Role = request.Role,
            IsActive = request.IsActive
        };

        var updated = await _usersService.UpdateUser(user, HttpContext.RequestAborted);
        if (updated == null) 
            return NotFound(new { message = $"User with id {id} not found" });

        _cache.Remove($"user_profile_{id}");

        return Ok(updated); 
    }


    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _usersService.DeleteUser(id, HttpContext.RequestAborted);
        if (!deleted) return NotFound(new { message = $"User with id {id} not found" });

        _cache.Remove($"user_profile_{id}");

        return Ok(new { message = "User deleted successfully" });
    }


    [Authorize]
    [HttpPatch("{id:int}/toggle-activity")]
    public async Task<IActionResult> ToggleActivity(int id, [FromBody] bool isActive)
    {
        int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var currentRole = Enum.Parse<RoleType>(User.FindFirstValue(ClaimTypes.Role) ?? "Employee");

        var result = await _usersService.UpdateActivity(id, isActive, currentUserId, currentRole);
        if (result == null)
            return Forbid();

        _cache.Remove($"user_profile_{id}");

        return Ok(result);
    }


    [Authorize]
    [HttpGet("profile")]
    public async Task<IActionResult> Me()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var key = $"user_profile_{userId}";

        if (_cache.TryGetValue(key, out var cached))
            return Ok(cached);

        var user = await _usersService.GetMe(userId);
        if (user == null) return NotFound();

        _cache.Set(key, user, TimeSpan.FromMinutes(5));
        return Ok(user);
    }


  
}
