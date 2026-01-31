using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using MuzoCRM.Domain.Interfaces;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM_server_DAL.Entities;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Application.Services.Users;

public class UsersService
{
    private readonly IUserRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly PasswordHasher<User> _passwordHasher;
    private readonly ILogger<UsersService> _logger;

    public UsersService(IUserRepository repository, IUnitOfWork unitOfWork, ILogger<UsersService> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _passwordHasher = new PasswordHasher<User>();
        _logger = logger;
    }

    public async Task<UserResponse?> GetById(int id, CancellationToken cancellationToken)
    {
        var user = await _repository.GetById(id, cancellationToken);
        if (user == null)
        {
            _logger.LogWarning("[GetById] User not found: {UserId}", id);
            return null;
        }

        _logger.LogInformation("[GetById] Retrieved user: {UserId}", id);
        return ToUserResponse(user);
    }

    public async Task<ResponseList<UserResponse>> GetAll(UserFilter filter, CancellationToken cancellationToken)
    {
        var users = await _repository.GetAll(filter, cancellationToken);

        _logger.LogInformation("[GetAll] Retrieved {Count} users", users.TotalCount);

        return new ResponseList<UserResponse>
        {
            Items = users.Items.Select(ToUserResponse).ToList(),
            TotalCount = users.TotalCount,
            Limit = users.Limit,
            Offset = users.Offset,
            Page = users.Page
        };
    }

    public async Task<UserResponse?> UpdateUser(User user, CancellationToken cancellationToken)
    {
        var existingUser = await _repository.GetById(user.Id, cancellationToken);
        if (existingUser == null)
        {
            _logger.LogWarning("[UpdateUser] User not found: {UserId}", user.Id);
            return null;
        }

        existingUser.FirstName = user.FirstName;
        existingUser.LastName = user.LastName;
        existingUser.PhoneNumber = user.PhoneNumber;
        existingUser.Role = user.Role;
        existingUser.IsActive = user.IsActive;

        _repository.Update(existingUser);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("[UpdateUser] Updated user: {UserId}", user.Id);

        return ToUserResponse(existingUser);
    }

    public async Task<bool> DeleteUser(int id, CancellationToken cancellationToken)
    {
        var user = await _repository.GetById(id, cancellationToken);
        if (user == null)
        {
            _logger.LogWarning("[DeleteUser] User not found: {UserId}", id);
            return false;
        }

        _repository.Delete(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("[DeleteUser] Deleted user: {UserId}", id);

        return true;
    }

    public async Task<UserResponse?> GetMe(int userId)
    {
        var user = await _repository.GetById(userId, CancellationToken.None);
        if (user == null)
        {
            _logger.LogWarning("[GetMe] User not found: {UserId}", userId);
            return null;
        }

        _logger.LogInformation("[GetMe] Retrieved profile for user: {UserId}", userId);
        return ToUserResponse(user);
    }

    public async Task<UserResponse?> UpdateActivity(int targetUserId, bool isActive, int currentUserId, RoleType currentRole)
    {
        var user = await _repository.GetById(targetUserId, CancellationToken.None);
        if (user == null)
        {
            _logger.LogWarning("[UpdateActivity] User not found: {UserId}", targetUserId);
            return null;
        }

        if (currentRole != RoleType.Admin && targetUserId != currentUserId)
        {
            _logger.LogWarning("[UpdateActivity] Permission denied for user {CurrentUserId} to change {TargetUserId}", currentUserId, targetUserId);
            return null;
        }

        user.IsActive = isActive;
        _repository.Update(user);
        await _unitOfWork.SaveChangesAsync(CancellationToken.None);

        _logger.LogInformation("[UpdateActivity] Updated activity for user {UserId} to {IsActive}", targetUserId, isActive);

        return ToUserResponse(user);
    }

   
    private UserResponse ToUserResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber,
            Role = user.Role,
            IsActive = user.IsActive,
        };
    }
}
