using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using PowerUp.Domain.Responses;
using MuzoCRM.Infrastructure.Repositories.Base;

namespace MuzoCRM.Infrastructure.Repositories;

public class CarrierRepository : RepositoryBase<Carrier>, ICarrierRepository
{
    public CarrierRepository(DataContext context) : base(context) { }

    public async Task<ResponseList<Carrier>> GetAll(CarrierFilter filter, CancellationToken cancellationToken)
    {
        var query = _context.Set<Carrier>()
            .Where(c => c.DeletedAt == null) 
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchField))
            query = query.Where(c => c.Name.Contains(filter.SearchField));

        if (filter.IsActive.HasValue)
            query = query.Where(c => c.IsActive == filter.IsActive.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        query = query.OrderByDescending(c => c.Id);

        if (filter.Limit > 0)
            query = query.Skip(filter.Offset).Take(filter.Limit);

        var items = await query.ToListAsync(cancellationToken);

        return new ResponseList<Carrier>
        {
            Items = items,
            TotalCount = totalCount,
            Limit = filter.Limit,
            Offset = filter.Offset,
            Page = filter.Limit > 0 ? filter.Offset / filter.Limit : 0
        };
    }
    public async ValueTask<Carrier?> GetById(int id, CancellationToken cancellationToken)
    {
        return await _context.Set<Carrier>()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id && c.DeletedAt == null, cancellationToken);
    }


    // CRUD
    public void Add(Carrier carrier) => base.Add(carrier);
    public void Update(Carrier carrier) => base.Update(carrier);
    public void Delete(Carrier carrier) => base.Delete(carrier);
}