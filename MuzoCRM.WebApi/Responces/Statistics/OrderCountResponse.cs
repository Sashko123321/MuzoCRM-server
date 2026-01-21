namespace MuzoCRM.WebApi.Responces;

public class OrderCountResponse
{
    public int TotalCountOrders { get; set; }
    public int CompletedCount { get; set; } 
    public int CanceledCount { get; set; }
    public int InProgressCount { get; set; }
   
    public double EfficiencyPercent { get; set; }
}