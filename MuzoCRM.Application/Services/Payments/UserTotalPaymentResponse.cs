namespace MuzoCRM.Application.Services.Payments;
public class UserTotalPaymentResponse
{
    public int UserId { get; set; }
    public string UserName { get; set; } = null!;

    // USD -> 1240.50
    // EUR -> 310.00
    public Dictionary<string, decimal> TotalByCurrency { get; set; } = new();
}
