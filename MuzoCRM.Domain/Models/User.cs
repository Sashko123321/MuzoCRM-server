using MuzoCRM_server_DAL.Entities;
using MuzoCRM.Domain.Models.Base;

namespace MuzoCRM.Domain.Models;


public class User : BaseModel
{
    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PasswordHash { get; set; }
    public string? PhoneNumber { get; set; }
    public RoleType Role { get; set; } = RoleType.User;
    public bool IsActive { get; set; }
    public List<Order> Orders { get; set; } = new();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
