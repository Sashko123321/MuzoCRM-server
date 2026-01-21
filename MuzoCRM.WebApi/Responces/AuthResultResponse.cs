namespace MuzoCRM.WebApi.Responces;

public class AuthResultResponse
{
    public string AccessToken { get; set; } = null!;
    public string RefreshToken { get; set; } = null!;
    public UserResponce User { get; set; } = null!;
}

