namespace MuzoCRM.Application.Services.Auth;

public class AuthResponse
{
    public required string Token { get; set; }
    public required string RefreshToken { get; set; }
    public required int UserId { get; set; }
}