using MuzoCRM.Domain.Models;

namespace MuzoCRM.WebApi.Responces;

public class CarrierResponce
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Telegram { get; set; }
    public string? VehicleType { get; set; }
    public double MaxLoadKg { get; set; }
    public bool IsActive { get; set; }

    public ICollection<string> FilesBase64 { get; set; } = new List<string>();
    // Нове поле для регіонів
    public List<DirectionForward> Regions { get; set; } = new();
}