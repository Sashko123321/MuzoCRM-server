using MuzoCRM_server_DAL.Entities;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.Domain.Interfaces.Repositories;

public interface IUserRepository
{
    Task<User[]> GetUsers(UserFilter filter);
    Task<User?> Get(int id);
    Task<User?> Add(User user);
    Task<User?> Update(User user);
    Task<User?> Delete(int id);

    Task<User?> GetByPhoneNumber(string phoneNumber);
    
    
    // ---------------- Для Curator ----------------

    // 🔥 refresh tokens
    Task<List<RefreshToken>> GetUserRefreshTokens(int userId);
    Task<RefreshToken?> GetRefreshToken(string token);
    Task AddRefreshToken(RefreshToken token);
    Task UpdateRefreshToken(RefreshToken token);
}