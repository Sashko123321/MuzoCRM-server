using MuzoCRM.Domain.Models;

namespace MuzoCRM.Application.Services.Cargos;


public class CargoResponce
{
    public int Id { get; set; }
    public string? Description { get; set; }
    public double WeightKg { get; set; }
    public string? Dimensions { get; set; }

    // 🔹 беремо дані клієнта через зв'язок Client
    public string? ClientName { get; set; }
    public string? ClientPhone { get; set; }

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