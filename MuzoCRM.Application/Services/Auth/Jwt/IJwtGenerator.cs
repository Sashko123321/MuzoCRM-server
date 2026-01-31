using MuzoCRM.Domain.Models;

namespace MuzoCRM.Application.Services.Auth.Jwt;

public interface IJwtGenerator
{
    string GenerateToken(User user);
    string GenerateRefreshToken();
}