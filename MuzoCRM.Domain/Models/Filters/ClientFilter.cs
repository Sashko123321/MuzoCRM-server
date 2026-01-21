namespace MuzoCRM.Domain.Models.Filters;

public class ClientFilter
{
    public string? SearchField { get; set; }
    public ClientStatus? Status { get; set; }
    public ClientType? Type { get; set; }
    public int Limit { get; set; } = 8;
    public int Offset { get; set; } = 0;
}