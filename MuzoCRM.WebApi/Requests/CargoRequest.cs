using MuzoCRM.Domain.Models;

namespace MuzoCRM.WebApi.Requests;

public class CargoRequest
{
    public string? Description { get; set; }
    public double WeightKg { get; set; }
    public string? Dimensions { get; set; }

    // 🔹 замість ClientName/ClientPhone тепер передається ClientId
    public int ClientId { get; set; } 

    public string? FromLocation { get; set; }
    public string? ToLocation { get; set; }
    public DateTime AvailableFrom { get; set; }
    public DateTime AvailableTo { get; set; }
    public DirectionForward DirectionForward { get; set; }

    public decimal Price { get; set; }
    public Currency Currency { get; set; }

    public string? Notes { get; set; }
    public bool IsActive { get; set; }
}