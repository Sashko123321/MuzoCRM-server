namespace MuzoCRM.Application.Services.Statistics;
public class WeeklyActivityResponse
{
    public DateTime Date { get; set; }
    public int CompletedCount { get; set; }
    public int CanceledCount { get; set; }
}