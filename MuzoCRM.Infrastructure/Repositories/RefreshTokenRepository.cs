using Microsoft.EntityFrameworkCore;
using MuzoCRM_server_DAL.Entities;
using MuzoCRM.Domain.Interfaces.Repositories;

namespace MuzoCRM.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly DataContext _context;

    public RefreshTokenRepository(DataContext context)
    {
        _context = context;
    }

    public async Task<RefreshToken?> GetByToken(string token, CancellationToken cancellationToken)
    {
        return await _context.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.Token == token, cancellationToken);
    }

    public void Add(RefreshToken token) => _context.RefreshTokens.Add(token);

   
}