using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM_server_DAL.Entities;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Domain.Interfaces.Repositories;

public interface IUserRepository
{
    Task<ResponseList<User>> GetAll(UserFilter filter, CancellationToken cancellationToken);
    ValueTask<User?> GetById(int id, CancellationToken cancellationToken);
    Task<User?> GetByPhoneNumber(string phoneNumber, CancellationToken cancellationToken);

    void Add(User user);
    void Update(User user);
    void Delete(User user);
    Task<List<User>> GetAllAdmins(CancellationToken cancellationToken = default);

    Task<RefreshToken?> GetRefreshToken(string token);
    Task AddRefreshToken(RefreshToken token);
    Task UpdateRefreshToken(RefreshToken token);
}