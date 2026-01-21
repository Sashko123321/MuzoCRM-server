using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.WebApi.Requests;
using MuzoCRM.WebApi.Responces;
using MuzoCRM.WebApi.Responces.Base;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using MuzoCRM_server_DAL.Entities;

namespace MuzoCRM.WebApi.Services;

public class UserService
{
    private readonly IUserRepository _repository;
    private readonly JwtSettings _jwtSettings;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public UserService(IUserRepository repository, IOptions<JwtSettings> jwtOptions)
    {
        _repository = repository;
        _jwtSettings = jwtOptions.Value;
    }

    // ---------------- REGISTER ----------------
    public async Task<UserResponce?> Register(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.PhoneNumber) || string.IsNullOrWhiteSpace(request.Password))
            return null;

        if (await _repository.GetByPhoneNumber(request.PhoneNumber) != null) return null;

        var user = new User
        {
            FirstName = request.FirstName ?? "",
            LastName = request.LastName ?? "",
            PhoneNumber = request.PhoneNumber,
            Role = request.Role,
            IsActive = true,
            CreatedAt = TimeHelper.NowKyiv(),
            PasswordHash = _passwordHasher.HashPassword(null, request.Password)
        };

        var created = await _repository.Add(user);
        return MapToResponce(created);
    }

    // ---------------- LOGIN ----------------
    public async Task<AuthResultResponse?> Login(string phoneNumber, string password)
    {
        var user = await _repository.GetByPhoneNumber(phoneNumber);
        if (user == null || !user.IsActive) return null;

        if (_passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password) != PasswordVerificationResult.Success)
            return null;

        return await GenerateTokensForUser(user);
    }

    // ---------------- Refresh token ----------------
    public async Task<AuthResultResponse?> RefreshToken(string refreshToken)
    {
        var token = await _repository.GetRefreshToken(refreshToken);
        if (token == null || token.IsRevoked || token.Expires < DateTime.UtcNow) return null;

        token.IsRevoked = true;
        await _repository.UpdateRefreshToken(token);

        var user = await _repository.Get(token.UserId);
        if (user == null || !user.IsActive) return null;

        return await GenerateTokensForUser(user);
    }

    public async Task<bool> Logout(string refreshToken)
    {
        var token = await _repository.GetRefreshToken(refreshToken);
        if (token == null) return false;

        token.IsRevoked = true;
        await _repository.UpdateRefreshToken(token);
        return true;
    }

    // ---------------- CRUD ----------------
    public async Task<PagedResponse<UserResponce>> GetUsers(UserFilter filter)
    {
        var users = await _repository.GetUsers(filter);
        return new PagedResponse<UserResponce>
        {
            Data = users.Select(MapToResponce).ToList(),
            Page = filter.Offset / filter.Limit + 1,
            PageSize = filter.Limit,
            TotalCount = users.Length,
            ElapsedMilliseconds = 0
        };
    }

    public async Task<UserResponce?> GetUserById(int id)
        => MapToResponce(await _repository.Get(id));

    public async Task<UserResponce?> UpdateUser(int id, UserRequest request)
    {
        var user = await _repository.Get(id);
        if (user == null) return null;

        user.FirstName = request.FirstName ?? user.FirstName;
        user.LastName = request.LastName ?? user.LastName;
        user.PhoneNumber = request.PhoneNumber ?? user.PhoneNumber;
        user.Role = request.Role;
        user.IsActive = request.IsActive;
        user.UpdatedAt = TimeHelper.NowKyiv();

        if (!string.IsNullOrWhiteSpace(request.Password))
            user.PasswordHash = _passwordHasher.HashPassword(user, request.Password);

        return MapToResponce(await _repository.Update(user));
    }

    public async Task<UserResponce?> RemoveUser(int id)
        => MapToResponce(await _repository.Delete(id));

    public async Task<UserResponce?> UpdateActivity(int id, bool isActive)
    {
        var user = await _repository.Get(id);
        if (user == null) return null;

        user.IsActive = isActive;
        return MapToResponce(await _repository.Update(user));
    }

    public async Task<UserResponce?> GetMe(int userId)
        => MapToResponce(await _repository.Get(userId));

    public async Task<UserResponce?> UpdateActivityWithRoleCheck(int targetUserId, bool isActive, int currentUserId, RoleType currentRole)
    {
        var targetUser = await _repository.Get(targetUserId);
        if (targetUser == null) return null;

        if (currentRole != RoleType.Admin) return null;

        targetUser.IsActive = isActive;
        return MapToResponce(await _repository.Update(targetUser));
    }

    // ---------------- HELPERS ----------------
    private UserResponce MapToResponce(User user) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        PhoneNumber = user.PhoneNumber,
        Role = user.Role,
        IsActive = user.IsActive
    };

    private async Task<AuthResultResponse> GenerateTokensForUser(User user)
    {
        // 🔹 JWT token
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.MobilePhone, user.PhoneNumber),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var accessToken = new JwtSecurityToken(
            _jwtSettings.Issuer,
            _jwtSettings.Audience,
            claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiresMinutes),
            signingCredentials: creds
        );

        // 🔹 refresh token
        var refreshToken = new RefreshToken
        {
            Token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64)),
            UserId = user.Id,
            Expires = DateTime.UtcNow.AddDays(7),
            IsRevoked = false
        };

        await _repository.AddRefreshToken(refreshToken);

        return new AuthResultResponse
        {
            AccessToken = new JwtSecurityTokenHandler().WriteToken(accessToken),
            RefreshToken = refreshToken.Token,
            User = MapToResponce(user)
        };
    }
}
