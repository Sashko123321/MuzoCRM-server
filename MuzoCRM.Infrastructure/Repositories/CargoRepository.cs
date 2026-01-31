using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using PowerUp.Domain.Responses;
using MuzoCRM.Infrastructure.Repositories.Base;

namespace MuzoCRM.Infrastructure.Repositories;

public class CargoRepository : RepositoryBase<Cargo>, ICargoRepository
{
    public CargoRepository(DataContext context) : base(context) { }

    public async Task<ResponseList<Cargo>> GetAll(CargoFilter filter, CancellationToken cancellationToken)
    {
        var query = _context.Set<Cargo>()
            .Where(c => c.DeletedAt == null) 
            .Include(c => c.Client)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchField))
            query = query.Where(c => c.Description.Contains(filter.SearchField));

        if (filter.IsActive.HasValue)
            query = query.Where(c => c.IsActive == filter.IsActive.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        query = query.OrderByDescending(c => c.Id);

        if (filter.Limit > 0)
            query = query.Skip(filter.Offset).Take(filter.Limit);

        var items = await query.ToListAsync(cancellationToken);

        return new ResponseList<Cargo>
        {
            Items = items,
            TotalCount = totalCount,
            Limit = filter.Limit,
            Offset = filter.Offset,
            Page = filter.Limit > 0 ? filter.Offset / filter.Limit : 0
        };
    }

    public async ValueTask<Cargo?> GetById(int id, CancellationToken cancellationToken)
    {
        return await _context.Set<Cargo>()
            .Where(c => c.DeletedAt == null)
            .Include(c => c.Client)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    // CRUD
    public void Add(Cargo cargo) => base.Add(cargo);
    public void Update(Cargo cargo) => base.Update(cargo);
    public void Delete(Cargo cargo) => base.Delete(cargo);
}