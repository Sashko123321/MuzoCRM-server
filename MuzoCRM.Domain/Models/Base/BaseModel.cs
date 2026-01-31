using System.ComponentModel.DataAnnotations;

namespace MuzoCRM.Domain.Models.Base;

public abstract class BaseModel
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    
    [Timestamp]
    public byte[] RowVersion { get; set; } = null!; // видалити 
}