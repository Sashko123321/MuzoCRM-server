using MuzoCRM_server_DAL.Entities;

namespace MuzoCRM.Domain.Interfaces.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByToken(string token, CancellationToken cancellationToken);
    void Add(RefreshToken token);
}