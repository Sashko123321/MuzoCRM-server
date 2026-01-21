using Microsoft.EntityFrameworkCore;
using MuzoCRM_server_DAL.Entities;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.Storage.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DataContext _context;
    public UserRepository(DataContext context)
    {
        _context = context;
    }

    public async Task<User[]> GetUsers(UserFilter filter)
    {
        var query = _context.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchField))
        {
            query = query.Where(u =>
                u.FirstName.Contains(filter.SearchField) ||
                u.LastName.Contains(filter.SearchField));
        }

        query = filter.Limit > 0
            ? query.OrderByDescending(u => u.Id)
                   .Skip(filter.Offset >= 0 ? filter.Offset : 0)
                   .Take(filter.Limit)
            : query.OrderByDescending(u => u.Id);

        return await query.ToArrayAsync();
    }

    public async Task<User?> Get(int id)
        => await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);

    public async Task<User?> Add(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User?> Update(User user)
    {
        var existing = await _context.Users.FindAsync(user.Id);
        if (existing == null) return null;

        _context.Entry(existing).CurrentValues.SetValues(user);
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<User?> Delete(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User?> GetByPhoneNumber(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber)) return null;

        return await _context.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
    }

    public async Task<List<RefreshToken>> GetUserRefreshTokens(int userId)
        => await _context.RefreshTokens.Where(rt => rt.UserId == userId).ToListAsync();

    public async Task<RefreshToken?> GetRefreshToken(string token)
        => await _context.RefreshTokens.Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == token);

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
}
