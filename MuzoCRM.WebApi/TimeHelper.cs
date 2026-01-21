namespace MuzoCRM.WebApi;

public static class TimeHelper
{
    public static DateTime NowKyiv()
    {
        var kyivTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Kiev");
        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, kyivTimeZone);
    }
}