using MuzoCRM.Domain.Models;

namespace MuzoCRM.Application.Services.Payments;

public class OrderPaymentResponce
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = null!;
    public string ClientName { get; set; } = null!;
    public int CarrierId { get; set; }
    public string CarrierName { get; set; } = null!;
    public Dictionary<string, decimal> AmountByCurrency { get; set; } = new();
    public decimal Percentage { get; set; }
    public Dictionary<string, decimal> FinalAmount { get; set; }
    public PaymentStatus Status { get; set; }
    public List<int> CargoIds { get; set; } = new();
}
