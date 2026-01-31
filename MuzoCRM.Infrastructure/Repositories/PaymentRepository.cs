using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.Infrastructure.Repositories.Base;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Infrastructure.Repositories;

public class PaymentRepository : RepositoryBase<OrderPayment>, IPaymentRepository
{
    public PaymentRepository(DataContext context) : base(context)
    {
        
    }

    public async Task<ResponseList<OrderPayment>> GetAll(PaymentFilter filter, CancellationToken cancellationToken = default)
    {
        IQueryable<OrderPayment> query = Set<OrderPayment>()
            .Include(p => p.Order)
                .ThenInclude(o => o.User)
            .Include(p => p.Order)
                .ThenInclude(o => o.Carrier)
            .Include(p => p.Order)
                .ThenInclude(o => o.Cargos)
                    .ThenInclude(c => c.Client);

        if (filter.Status.HasValue)
            query = query.Where(p => p.Status == filter.Status.Value);

        if (!string.IsNullOrWhiteSpace(filter.SearchField))
            query = query.Where(p =>
                p.Order.User.FirstName.Contains(filter.SearchField) ||
                p.Order.User.LastName.Contains(filter.SearchField));

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.Id)
            .Skip(filter.Offset)
            .Take(filter.Limit)
            .ToListAsync(cancellationToken);

        return new ResponseList<OrderPayment>
        {
            Items = items,
            TotalCount = total,
            Limit = filter.Limit,
            Offset = filter.Offset,
            Page = filter.Limit > 0 ? filter.Offset / filter.Limit : 0
        };
    }

    public async ValueTask<OrderPayment?> GetById(int id, CancellationToken cancellationToken = default)
    {
        return await Set<OrderPayment>()
            .Include(p => p.Order)
                .ThenInclude(o => o.User)
            .Include(p => p.Order)
                .ThenInclude(o => o.Carrier)
            .Include(p => p.Order)
                .ThenInclude(o => o.Cargos)
                    .ThenInclude(c => c.Client)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<ResponseList<OrderPayment>> GetUserPayments(int userId, PaymentStatus? status, CancellationToken cancellationToken = default)
    {
        IQueryable<OrderPayment> query = Set<OrderPayment>()
            .Include(p => p.Order)
                .ThenInclude(o => o.Cargos)
                    .ThenInclude(c => c.Client)
            .Include(p => p.Order)
                .ThenInclude(o => o.User)
            .Where(p => p.Order.UserId == userId);

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.Id)
            .ToListAsync(cancellationToken);

        return new ResponseList<OrderPayment>
        {
            Items = items,
            TotalCount = total,
            Limit = total,
            Offset = 0,
            Page = 0
        };
    }

    // CRUD
    public void Add(OrderPayment payment) => base.Add(payment);
    public void Update(OrderPayment payment) => base.Update(payment);
    public void Delete(OrderPayment payment) => base.Delete(payment);
}
