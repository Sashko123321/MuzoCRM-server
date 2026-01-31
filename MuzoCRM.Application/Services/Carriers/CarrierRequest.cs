using MuzoCRM.Domain.Models;

namespace MuzoCRM.Application.Services.Carriers;


public class CarrierRequest
{
    public string Name { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string? Telegram { get; set; }
    public string VehicleType { get; set; } = null!;
    public double MaxLoadKg { get; set; }
    public bool IsActive { get; set; }
    public ICollection<string> FilesBase64 { get; set; } = new List<string>();
    // Нове поле для регіонів
    public List<DirectionForward> Regions { get; set; } = new();
}