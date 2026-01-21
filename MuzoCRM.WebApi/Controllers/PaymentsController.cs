using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.WebApi.Requests;
using MuzoCRM.WebApi.Requests.Payments;
using MuzoCRM.WebApi.Responces;
using MuzoCRM.WebApi.Services;

namespace MuzoCRM.WebApi.Controllers;
//https://localhost:44385/api/payments/37/percentage 
[ApiController]
[Route("api/payments")]
public class PaymentController : ControllerBase
{
    private readonly PaymentService _paymentService;

    public PaymentController(PaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    // Отримати всі виплати з фільтром
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] PaymentFilter filter)
    {
        var payments = await _paymentService.GetPayments(filter);
        return Ok(payments);
    }

    // PATCH зміна статусу
    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdatePaymentStatusRequest request)
    {
        var updated = await _paymentService.UpdateStatus(id, request);
        if (updated == null)
            return NotFound(new { message = $"Payment with id {id} not found." });

        return Ok(updated);
    }

    // PATCH зміна відсотка
    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/percentage")]
    public async Task<IActionResult> UpdatePercentage(int id, [FromBody] UpdatePaymentPercentageRequest request)
    {
        var updated = await _paymentService.UpdatePercentage(id, request);
        if (updated == null)
            return NotFound(new { message = $"Payment with id {id} not found." });

        return Ok(updated);
    }
    
    [Authorize]
    [HttpGet("me/total-payments")]
    public async Task<IActionResult> GetMyTotalPayments(
        [FromQuery] PaymentStatus? status)
    {
        int userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var result = await _paymentService
            .GetTotalPaymentsByUser(userId, status);

        return Ok(result ?? new UserTotalPaymentResponse
        {
            UserId = userId,
            UserName = string.Empty,
            TotalByCurrency = new Dictionary<string, decimal>()
        });
    }

    
    [Authorize(Roles = "Admin")]
    [HttpGet("users/{userId:int}/total-payments")]
    public async Task<IActionResult> GetUserTotalPayments(
        int userId,
        [FromQuery] PaymentStatus? status)
    {
        var result = await _paymentService
            .GetTotalPaymentsByUser(userId, status);

        if (result == null)
            return Ok(new UserTotalPaymentResponse
            {
                UserId = userId,
                UserName = string.Empty,
                TotalByCurrency = new Dictionary<string, decimal>()
            });

        return Ok(result);
    }


}