
using System.Security.Claims;
using MuzoCRM.Application.Services.Statistics;
using MuzoCRM.Domain.Models;

namespace MuzoCRM.WebApi.Endpoints;

public static class StatisticsEndpoints
{
    public static IEndpointRouteBuilder UseStatisticsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/infos").RequireAuthorization();

        (int UserId, RoleType Role) GetCurrentUser(ClaimsPrincipal user)
        {
            var userIdClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim))
                throw new UnauthorizedAccessException("UserId not found in token.");

            var roleClaim = user.FindFirstValue(ClaimTypes.Role) ?? "User";

            int userId = int.Parse(userIdClaim);
            RoleType role = Enum.Parse<RoleType>(roleClaim);

            return (userId, role);
        }

        group.MapGet("orders", async (ClaimsPrincipal user, CancellationToken cancellationToken, StatisticsService service) =>
        {
            var (userId, role) = GetCurrentUser(user);
            var result = await service.GetOrderStats(userId, role, cancellationToken);
            return Results.Ok(result);
        });

        group.MapGet("cargos", async (ClaimsPrincipal user, CancellationToken cancellationToken, StatisticsService service) =>
        {
            var (userId, role) = GetCurrentUser(user);
            var result = await service.GetCargoStats(userId, role, cancellationToken);
            return Results.Ok(result);
        });

        group.MapGet("carriers", async (ClaimsPrincipal user, CancellationToken cancellationToken, StatisticsService service) =>
        {
            var (userId, role) = GetCurrentUser(user);
            var result = await service.GetCarrierStats(userId, role, cancellationToken);
            return Results.Ok(result);
        });

        group.MapGet("activity/weekly", async (ClaimsPrincipal user, CancellationToken cancellationToken, StatisticsService service) =>
        {
            var (userId, role) = GetCurrentUser(user);
            var data = await service.GetWeeklyActivityAsync(userId, role, cancellationToken);
            return Results.Ok(data);
        });

        group.MapGet("orders/recent", async (ClaimsPrincipal user, CancellationToken cancellationToken, StatisticsService service) =>
        {
            var (userId, role) = GetCurrentUser(user);
            var orders = await service.GetRecentOrdersAsync(userId, role, cancellationToken);
            return Results.Ok(orders);
        });

        return app;
    }
}
