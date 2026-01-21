using System.ComponentModel.DataAnnotations;

namespace MuzoCRM.Domain.Models.Base;

public abstract class BaseModel
{
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    [Timestamp]
    public byte[] RowVersion { get; set; } = null!;
}