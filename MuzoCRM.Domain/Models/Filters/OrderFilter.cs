namespace MuzoCRM.Domain.Models.Filters;

public class OrderFilter
{
    public string? SearchField { get; set; }
    public OrderStatus? Status { get; set; }
    public int Limit { get; set; } = 8;
    public int Offset { get; set; } = 0;
}