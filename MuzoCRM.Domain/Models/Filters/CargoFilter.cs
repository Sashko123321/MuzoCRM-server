namespace MuzoCRM.Domain.Models.Filters;

public class CargoFilter
{
    public string? SearchField { get; set; }
    public bool? IsActive { get; set; }
    public int Limit { get; set; } = 8;
    public int Offset { get; set; }= 0;
}