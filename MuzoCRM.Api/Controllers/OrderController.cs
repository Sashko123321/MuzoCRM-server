
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuzoCRM.Application.Services.Orders;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.WebApi.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrderController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrderController(OrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrderRequest request, CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null) return Unauthorized();

        var userId = int.Parse(userIdClaim);
        var order = await _orderService.CreateOrder(userId, request, cancellationToken);
        return Ok(order);
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] OrderFilter filter, CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null) return Unauthorized();
        var currentUserId = int.Parse(userIdClaim);

        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value ?? "User";
        var role = Enum.Parse<RoleType>(roleClaim);

        var orders = await _orderService.GetOrders(filter, currentUserId, role, cancellationToken);
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var order = await _orderService.GetOrderById(id, cancellationToken);
        if (order == null) return NotFound(new { message = $"Order {id} not found" });
        return Ok(order);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] OrderStatus status, CancellationToken cancellationToken)
    {
        var updated = await _orderService.UpdateStatus(id, status, cancellationToken);
        if (updated == null) return NotFound(new { message = $"Order {id} not found" });
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _orderService.DeleteOrder(id, cancellationToken);
        if (deleted == null) return NotFound(new { message = $"Order {id} not found" });
        return Ok(deleted);
    }

    [HttpPatch("{id:int}/payment-status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdatePaymentStatus(int id, [FromBody] PaymentStatus status, CancellationToken cancellationToken)
    {
        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value ?? "User";
        var role = Enum.Parse<RoleType>(roleClaim);

        var updated = await _orderService.UpdatePaymentStatus(id, status, role, cancellationToken);
        if (updated == null) return NotFound(new { message = $"Order {id} not found" });

        return Ok(updated);
    }
}
