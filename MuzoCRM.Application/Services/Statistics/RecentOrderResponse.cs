using MuzoCRM.Domain.Models;

namespace MuzoCRM.Application.Services.Statistics;

public class RecentOrderResponse
{
    public int Id { get; set; }
    public OrderStatus Status { get; set; }
    public string CarrierName { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}