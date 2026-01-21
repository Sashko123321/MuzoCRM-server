using MuzoCRM.Domain.Models;

namespace MuzoCRM.WebApi.Requests.Payments;

public class UpdatePaymentStatusRequest
{
    public PaymentStatus Status { get; set; }
}