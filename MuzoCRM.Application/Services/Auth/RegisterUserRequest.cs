using MuzoCRM.Domain.Models;

namespace MuzoCRM.Application.Services.Auth;

public class RegisterUserRequest
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Password { get; set; }
    public required string PhoneNumber { get; set; }
}