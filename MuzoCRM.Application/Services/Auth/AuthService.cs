using MuzoCRM_server_DAL.Entities;
using MuzoCRM.Application.Services.Auth.Jwt;
using MuzoCRM.Domain.Interfaces;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using PowerUp.Shared.Hash;
using Microsoft.Extensions.Logging;

namespace MuzoCRM.Application.Services.Auth;

public class AuthService
{
    private readonly IJwtGenerator _generator;
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;   
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IJwtGenerator generator, 
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository, 
        IUnitOfWork unitOfWork,
        ILogger<AuthService> logger)
    {
        _generator = generator;
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<AuthResponse> Login(LoginUserRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Спроба входу користувача з телефоном {PhoneNumber}", request.PhoneNumber);

        var user = await _userRepository.GetByPhoneNumber(request.PhoneNumber, cancellationToken);

        if (user == null)
        {
            _logger.LogWarning("Користувача з телефоном {PhoneNumber} не знайдено", request.PhoneNumber);
            throw new ArgumentException($"User with phone {request.PhoneNumber} not found");
        }

        if (!HasherUtil.VerifyPassword(request.Password, user.PasswordHash))
        {
            _logger.LogWarning("Невірний пароль для користувача {PhoneNumber}", request.PhoneNumber);
            throw new ArgumentException($"User with phone {request.PhoneNumber} does not match password");
        }

        var jwt = _generator.GenerateToken(user);
        var refreshToken = _generator.GenerateRefreshToken();

        _refreshTokenRepository.Add(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshToken,
            Expires = DateTime.UtcNow.AddDays(7)
        });

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Користувач {UserId} успішно увійшов", user.Id);

        return new AuthResponse
        {
            Token = jwt,
            RefreshToken = refreshToken,
            UserId = user.Id
        };
    }

    public async Task<AuthResponse> RefreshToken(string refreshToken, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Спроба оновити токен: {RefreshToken}", refreshToken);

        var tokenEntity = await _refreshTokenRepository.GetByToken(refreshToken, cancellationToken);

        if (tokenEntity == null || tokenEntity.IsRevoked || tokenEntity.Expires < DateTime.UtcNow)
        {
            _logger.LogWarning("Невалідний або прострочений refresh token: {RefreshToken}", refreshToken);
            throw new UnauthorizedAccessException("Invalid refresh token");
        }

        tokenEntity.IsRevoked = true;

        var jwt = _generator.GenerateToken(tokenEntity.User);
        var newRefreshToken = _generator.GenerateRefreshToken();

        _refreshTokenRepository.Add(new RefreshToken
        {
            UserId = tokenEntity.UserId,
            Token = newRefreshToken,
            Expires = DateTime.UtcNow.AddDays(7)
        });

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Refresh token користувача {UserId} оновлено", tokenEntity.UserId);

        return new AuthResponse
        {
            Token = jwt,
            RefreshToken = newRefreshToken,
            UserId = tokenEntity.UserId
        };
    }

    public async Task<AuthResponse> Register(RegisterUserRequest request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Спроба реєстрації користувача з телефоном {PhoneNumber}", request.PhoneNumber);

        var existingUser = await _userRepository.GetByPhoneNumber(request.PhoneNumber, cancellationToken);
        if (existingUser != null)
        {
            _logger.LogWarning("Користувач з телефоном {PhoneNumber} вже існує", request.PhoneNumber);
            throw new ArgumentException($"User with phone {request.PhoneNumber} already exists");
        }

        var user = new User
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            PhoneNumber = request.PhoneNumber,
            PasswordHash = HasherUtil.HashPassword(request.Password),
            Role = RoleType.User,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        };

        _userRepository.Add(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Користувач {UserId} успішно зареєстрований", user.Id);

        return new AuthResponse
        {
            Token = _generator.GenerateToken(user), 
            RefreshToken = _generator.GenerateRefreshToken(),
            UserId = user.Id
        };
    }
}
