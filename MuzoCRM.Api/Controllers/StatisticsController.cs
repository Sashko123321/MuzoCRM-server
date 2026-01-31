using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuzoCRM.Application.Services.Statistics;
using MuzoCRM.Domain.Models;

namespace MuzoCRM.WebApi.Controllers;

// [ApiController]
// [Route("api/infos")]
// [Authorize]
public class StatisticsController 
{
    /*private readonly StatisticsService _statisticsService;

    public StatisticsController(StatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    private (int UserId, RoleType Role) GetCurrentUser()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdClaim))
            throw new UnauthorizedAccessException("UserId not found in token.");

        var roleClaim = User.FindFirstValue(ClaimTypes.Role) ?? "User";

        int userId = int.Parse(userIdClaim);
        RoleType role = Enum.Parse<RoleType>(roleClaim);

        return (userId, role);
    }

    [HttpGet("orders")]
    public async Task<ActionResult<OrderCountResponse>> GetOrderStats(CancellationToken cancellationToken)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _statisticsService.GetOrderStats(userId, role, cancellationToken);
        return Ok(result);
    }

    [HttpGet("cargos")]
    public async Task<ActionResult<CargoCountResponse>> GetCargoStats(CancellationToken cancellationToken)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _statisticsService.GetCargoStats(userId, role, cancellationToken);
        return Ok(result);
    }

    [HttpGet("carriers")]
    public async Task<ActionResult<CarrierCountResponse>> GetCarrierStats(CancellationToken cancellationToken)
    {
        var (userId, role) = GetCurrentUser();
        var result = await _statisticsService.GetCarrierStats(userId, role, cancellationToken);
        return Ok(result);
    }

    [HttpGet("activity/weekly")]
    public async Task<IActionResult> GetWeeklyActivity(CancellationToken cancellationToken)
    {
        var (userId, role) = GetCurrentUser();
        var data = await _statisticsService.GetWeeklyActivityAsync(userId, role, cancellationToken);
        return Ok(data);
    }

    [HttpGet("orders/recent")]
    public async Task<IActionResult> GetRecentOrders(CancellationToken cancellationToken)
    {
        var (userId, role) = GetCurrentUser();
        var orders = await _statisticsService.GetRecentOrdersAsync(userId, role, cancellationToken);
        return Ok(orders);
    }*/
}
