namespace MuzoCRM.Domain.Models.Filters;

public class UserFilter
{
    public string? SearchField { get; set; }
    public bool? IsBlocked { get; set; }
    public int Limit { get; set; } = 8;
    public int Offset { get; set; } = 0;
}