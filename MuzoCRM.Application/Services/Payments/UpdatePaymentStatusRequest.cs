using MuzoCRM.Domain.Models;

namespace MuzoCRM.Application.Services.Payments;

public class UpdatePaymentStatusRequest
{
    public PaymentStatus Status { get; set; }
}