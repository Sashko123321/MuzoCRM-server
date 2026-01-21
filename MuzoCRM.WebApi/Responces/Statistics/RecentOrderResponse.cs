using MuzoCRM.Domain.Models;

namespace MuzoCRM.WebApi.Responces;

public class RecentOrderResponse
{
    public int Id { get; set; }
    public OrderStatus Status { get; set; }
    public string CarrierName { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}