namespace MuzoCRM.Domain.Models.Filters;

public class PaymentFilter
{
    public PaymentStatus? Status { get; set; }
    public string? SearchField { get; set; }
    public int Limit { get; set; } = 0;   // 0 = всі записи
    public int Offset { get; set; } = 0;
}