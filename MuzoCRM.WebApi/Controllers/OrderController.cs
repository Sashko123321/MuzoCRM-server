using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuzoCRM.WebApi.Requests;
using MuzoCRM.WebApi.Services;
using System.Security.Claims;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.WebApi.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize] // всі ендпоінти тільки для авторизованих
public class OrderController : ControllerBase
{
    private readonly OrderService _orderService;

    public OrderController(OrderService orderService)
    {
        _orderService = orderService;
    }

    // ---------------- Create ----------------
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] OrderRequest request)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null) return Unauthorized();

        var userId = int.Parse(userIdClaim);
        var order = await _orderService.CreateOrder(userId, request);
        return Ok(order);
    }

    // ---------------- Get all ----------------
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] OrderFilter filter)
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (userIdClaim == null) return Unauthorized();

        var currentUserId = int.Parse(userIdClaim);

        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value ?? "Employee";
        var role = Enum.Parse<RoleType>(roleClaim);

        var orders = await _orderService.GetOrders(filter, currentUserId, role);
        return Ok(orders);
    }


    // ---------------- Get by ID ----------------
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _orderService.GetOrderById(id);
        if (order == null) return NotFound(new { message = $"Order {id} not found" });
        return Ok(order);
    }

    // ---------------- Update status ----------------
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] OrderStatus status)
    {
        var updated = await _orderService.UpdateStatus(id, status);
        if (updated == null) return NotFound(new { message = $"Order {id} not found" });
        return Ok(updated);
    }

    // ---------------- Delete ----------------
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _orderService.DeleteOrder(id);
        if (deleted == null) return NotFound(new { message = $"Order {id} not found" });
        return Ok(deleted);
    }
    
    [HttpPatch("{id:int}/payment-status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdatePaymentStatus(
        int id,
        [FromBody] PaymentStatus status)
    {
        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value ?? "Employee";
        var role = Enum.Parse<RoleType>(roleClaim);

        var updated = await _orderService.UpdatePaymentStatus(id, status, role);
        if (updated == null)
            return NotFound(new { message = $"Order {id} not found" });

        return Ok(updated);
    }

}