using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM_server_DAL.Entities;
using MuzoCRM.Infrastructure.Repositories.Base;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Infrastructure.Repositories;

public sealed class UserRepository : RepositoryBase<User>, IUserRepository
{
    private readonly PasswordHasher<User> _passwordHasher;

    public UserRepository(DataContext context) : base(context)
    {
        _passwordHasher = new PasswordHasher<User>();
    }

    public async Task<ResponseList<User>> GetAll(UserFilter filter, CancellationToken cancellationToken)
    {
        var query = Set<User>();

        if (!string.IsNullOrWhiteSpace(filter.SearchField))
        {
            query = query.Where(u =>
                u.FirstName.Contains(filter.SearchField) ||
                u.LastName.Contains(filter.SearchField) ||
                u.PhoneNumber.Contains(filter.SearchField));
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(u => u.Id)
            .Skip(filter.Offset)
            .Take(filter.Limit)
            .ToListAsync(cancellationToken);

        return new ResponseList<User>
        {
            Items = items,
            TotalCount = total,
            Limit = filter.Limit,
            Offset = filter.Offset,
            Page = filter.Limit > 0 ? filter.Offset / filter.Limit : 0
        };
    }

    public override async ValueTask<User?> GetById(int id, CancellationToken cancellationToken)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<User?> GetByPhoneNumber(string phoneNumber, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber)) return null;

        return await _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
    }

    public async Task<bool> Register(User user, string password, CancellationToken cancellationToken)
    {
        var exists = await _context.Users
            .AnyAsync(u => u.PhoneNumber == user.PhoneNumber, cancellationToken);

        if (exists) return false;

        user.GetType()
            .GetProperty("PasswordHash",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .SetValue(user, _passwordHasher.HashPassword(user, password));

        Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<User?> Login(string phoneNumber, string password, CancellationToken cancellationToken)
    {
        var user = await _context.Users .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber, cancellationToken);

        if (user == null) return null;

        var hash = (string)user.GetType()
            .GetProperty("PasswordHash",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .GetValue(user)!;

        var result = _passwordHasher.VerifyHashedPassword(user, hash, password);

        return result == PasswordVerificationResult.Success ? user : null;
    }

    public async Task<List<RefreshToken>> GetUserRefreshTokens(int userId)
    {
        return await _context.RefreshTokens
            .AsNoTracking()
            .Where(rt => rt.UserId == userId)
            .ToListAsync();
    }

    public async Task<RefreshToken?> GetRefreshToken(string token)
    {
        return await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == token);
    }

    public async Task AddRefreshToken(RefreshToken token)
    {
        _context.RefreshTokens.Add(token);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateRefreshToken(RefreshToken token)
    {
        _context.RefreshTokens.Update(token);
        await _context.SaveChangesAsync();
    }
    public async Task<List<User>> GetAllAdmins(CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(u => u.Role == RoleType.Admin) 
            .ToListAsync(cancellationToken);
    }
    public new void Update(User user) => base.Update(user);
    public new void Delete(User user) => base.Delete(user);
}
