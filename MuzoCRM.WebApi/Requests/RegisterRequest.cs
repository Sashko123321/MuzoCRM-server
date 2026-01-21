using MuzoCRM.Domain.Models;

namespace MuzoCRM.WebApi.Requests;

public class RegisterRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Password { get; set; } 
    public string? PhoneNumber { get; set; }
    public RoleType Role { get; set; }
    
}