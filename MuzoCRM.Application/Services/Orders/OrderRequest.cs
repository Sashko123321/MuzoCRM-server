using MuzoCRM.Domain.Models;

namespace MuzoCRM.Application.Services.Orders;


public class OrderRequest
{
    public int CarrierId { get; set; }
    public List<int> CargoIds { get; set; } = new();
    public decimal Percentage { get; set; }
    public CommissionFor CommissionFor { get; set; }
}