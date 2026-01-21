namespace MuzoCRM.WebApi.Responces;

public class WeeklyActivityResponse
{
    public DateTime Date { get; set; }
    public int CompletedCount { get; set; }
    public int CanceledCount { get; set; }
}