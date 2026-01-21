using MuzoCRM.Domain.Models.Base;

namespace MuzoCRM.Domain.Models;

public class Cargo : BaseModel
{
    public int Id { get; set; }

    public string Description { get; set; } = null!;
    public double WeightKg { get; set; }
    public string Dimensions { get; set; } = null!;
    
    // Зв'язок із клієнтом
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;

    public string FromLocation { get; set; } = null!;
    public string ToLocation { get; set; } = null!;
    public DateTime AvailableFrom { get; set; }
    public DateTime AvailableTo { get; set; }
    public DirectionForward DirectionForward { get; set; }

    public decimal Price { get; set; }
    public Currency Currency { get; set; }

    public string? Notes { get; set; }
    public bool IsActive { get; set; }

    public int? OrderId { get; set; }
    public Order? Order { get; set; }

    public int? TelegramMessageId { get; set; }
}

