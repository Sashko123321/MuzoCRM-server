namespace MuzoCRM.Application.Services.Auth;


public class LoginUserRequest
{
    public required string PhoneNumber { get; set; }
    public required string Password { get; set; }
}