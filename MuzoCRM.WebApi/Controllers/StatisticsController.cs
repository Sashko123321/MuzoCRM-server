using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using MuzoCRM.WebApi.Responces;
using MuzoCRM.WebApi.Services;
using MuzoCRM.Domain.Models; // Для RoleType, якщо потрібен

namespace MuzoCRM.WebApi.Controllers;

[ApiController]
[Route("api/infos")]
[Authorize] // 🔒 Вимагаємо авторизацію через JWT
public class StatisticsController : ControllerBase
{
    private readonly StatisticsService _statisticsService;

    public StatisticsController(StatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    // --- Допоміжний метод для отримання UserId та Role з JWT ---
    private (int UserId, RoleType Role) GetCurrentUser()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim))
            throw new UnauthorizedAccessException("UserId not found in token.");

        var roleClaim = User.FindFirstValue(ClaimTypes.Role) ?? "Employee";

        int userId = int.Parse(userIdClaim);
        RoleType role = Enum.Parse<RoleType>(roleClaim);

        return (userId, role);
    }

    [HttpGet("orders")]
    public async Task<ActionResult<OrderCountResponse>> GetOrderStats()
    {
        var (userId, role) = GetCurrentUser();
        var result = await _statisticsService.GetOrderStats(userId, role);
        return Ok(result);
    }

    [HttpGet("cargos")]
    public async Task<ActionResult<CargoCountResponse>> GetCargoStats()
    {
        var (userId, role) = GetCurrentUser();
        var result = await _statisticsService.GetCargoStats(userId, role);
        return Ok(result);
    }

    [HttpGet("carriers")]
    public async Task<ActionResult<CarrierCountResponse>> GetCarrierStats()
    {
        var (userId, role) = GetCurrentUser();
        var result = await _statisticsService.GetCarrierStats(userId, role);
        return Ok(result);
    }
    [HttpGet("activity/weekly")]
    public async Task<IActionResult> GetWeeklyActivity()
    {
        var (userId, role) = GetCurrentUser();
        var data = await _statisticsService.GetWeeklyActivityAsync(userId, role);
        return Ok(data);
    }
    [HttpGet("orders/recent")]
    public async Task<IActionResult> GetRecentOrders()
    {
        var (userId, role) = GetCurrentUser();
        var orders = await _statisticsService.GetRecentOrdersAsync(userId, role);
        return Ok(orders);
    }
}
