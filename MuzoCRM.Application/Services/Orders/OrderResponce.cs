using MuzoCRM.Domain.Models;

namespace MuzoCRM.Application.Services.Orders;


public class OrderResponce
{
    public int Id { get; set; }
    public OrderStatus Status { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public decimal Percentage { get; set; }
    public CommissionFor CommissionFor { get; set; }

    public int UserId { get; set; }
    public string UserName { get; set; } = null!;

    public int CarrierId { get; set; }
    public string CarrierName { get; set; } = null!;

    public List<int> CargoIds { get; set; } = new();

    // Нова властивість — Total по валютах
    public Dictionary<Currency, decimal> Total { get; set; } = new();
}