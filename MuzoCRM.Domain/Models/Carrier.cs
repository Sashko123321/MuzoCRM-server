using MuzoCRM.Domain.Models.Base;

namespace MuzoCRM.Domain.Models;

public class Carrier : BaseModel
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string? Telegram { get; set; }
    public string VehicleType { get; set; } = null!;
    public double MaxLoadKg { get; set; }
    public bool IsActive { get; set; }

    public ICollection<string> FilesBase64 { get; set; } = new List<string>();

    public List<Order> Orders { get; set; } = new();
    public List<DirectionForward> Regions { get; set; } = new();
}
