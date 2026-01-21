namespace MuzoCRM.WebApi.Requests;

public class LoginRequest
{
    public string PhoneNumber { get; set; } = null!;
    public string? Password { get; set; }
}
