
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuzoCRM.Application.Services.Payments;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.WebApi.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentController : ControllerBase
{
    private readonly PaymentsService _paymentsService;

    public PaymentController(PaymentsService paymentsService)
    {
        _paymentsService = paymentsService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PaymentFilter filter, CancellationToken cancellationToken)
    {
        var payments = await _paymentsService.GetPayments(filter, cancellationToken);
        return Ok(payments);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdatePaymentStatusRequest request, CancellationToken cancellationToken)
    {
        var updated = await _paymentsService.UpdateStatus(id, request, cancellationToken);
        if (updated == null)
            return NotFound(new { message = $"Payment with id {id} not found." });

        return Ok(updated);
    }

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/percentage")]
    public async Task<IActionResult> UpdatePercentage(int id, [FromBody] UpdatePaymentPercentageRequest request, CancellationToken cancellationToken)
    {
        var updated = await _paymentsService.UpdatePercentage(id, request, cancellationToken);
        if (updated == null)
            return NotFound(new { message = $"Payment with id {id} not found." });

        return Ok(updated);
    }
    
    [HttpGet("me/total-payments")]
    public async Task<IActionResult> GetMyTotalPayments([FromQuery] PaymentStatus? status, CancellationToken cancellationToken)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _paymentsService.GetTotalPaymentsByUser(userId, status, cancellationToken);

        return Ok(result ?? new UserTotalPaymentResponse
        {
            UserId = userId,
            UserName = string.Empty,
            TotalByCurrency = new Dictionary<string, decimal>()
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("users/{userId:int}/total-payments")]
    public async Task<IActionResult> GetUserTotalPayments(int userId, [FromQuery] PaymentStatus? status, CancellationToken cancellationToken)
    {
        var result = await _paymentsService.GetTotalPaymentsByUser(userId, status, cancellationToken);

        return Ok(result ?? new UserTotalPaymentResponse
        {
            UserId = userId,
            UserName = string.Empty,
            TotalByCurrency = new Dictionary<string, decimal>()
        });
    }
}
