using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.Infrastructure.Repositories.Base;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Infrastructure.Repositories;

public class OrderRepository : RepositoryBase<Order>, IOrderRepository
{
    public OrderRepository(DataContext context) : base(context) { }

    public async Task<ResponseList<Order>> GetAll(OrderFilter filter, CancellationToken cancellationToken)
    {
        IQueryable<Order> query = Set<Order>()
            .Where(o => o.DeletedAt == null)
            .Include(o => o.User)
            .Include(o => o.Carrier)
            .Include(o => o.Cargos);


        if (filter.Status.HasValue)
            query = query.Where(o => o.Status == filter.Status.Value);

        if (!string.IsNullOrWhiteSpace(filter.SearchField))
            query = query.Where(o =>
                o.User.FirstName.Contains(filter.SearchField) ||
                o.User.LastName.Contains(filter.SearchField));

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(o => o.Id)
            .Skip(filter.Offset)
            .Take(filter.Limit)
            .ToListAsync(cancellationToken);

        return new ResponseList<Order>
        {
            Items = items,
            TotalCount = total,
            Limit = filter.Limit,
            Offset = filter.Offset,
            Page = filter.Limit > 0 ? filter.Offset / filter.Limit : 0
        };
    }

    public async ValueTask<Order?> GetById(int id, CancellationToken cancellationToken)
    {
        return await Set<Order>()
            .Where(o => o.DeletedAt == null)
            .Include(o => o.User)
            .Include(o => o.Carrier)
            .Include(o => o.Cargos)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    }

    public async Task<ResponseList<Order>> GetOrdersWithoutCargos(CancellationToken cancellationToken)
    {
        IQueryable<Order> query = Set<Order>()
            .Where(o => o.DeletedAt == null)
            .Include(o => o.User)
            .Include(o => o.Carrier)
            .Include(o => o.Cargos)
            .Where(o => !o.Cargos.Any());


        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(o => o.Id)
            .ToListAsync(cancellationToken);

        return new ResponseList<Order>
        {
            Items = items,
            TotalCount = total,
            Limit = total,
            Offset = 0,
            Page = 0
        };
    }

    // CRUD
    public void Add(Order order) => base.Add(order);
    public void Update(Order order) => base.Update(order);
    public void Delete(Order order) => base.Delete(order);
}
