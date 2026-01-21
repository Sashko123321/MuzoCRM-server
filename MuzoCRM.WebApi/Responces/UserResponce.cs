using MuzoCRM.Domain.Models;

namespace MuzoCRM.WebApi.Responces;

public class UserResponce
{
    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public RoleType Role { get; set; }
    public bool IsActive { get; set; }
}