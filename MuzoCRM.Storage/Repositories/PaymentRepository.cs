using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.Storage.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly DataContext _context;

    public PaymentRepository(DataContext context)
    {
        _context = context;
    }

    public async Task<OrderPayment[]> GetPayments(PaymentFilter filter)
    {
        var query = _context.OrderPayment
            .Include(p => p.Order)
                .ThenInclude(o => o.User)
            .Include(p => p.Order)
                .ThenInclude(o => o.Carrier)
            .Include(p => p.Order)
                .ThenInclude(o => o.Cargos)
                    .ThenInclude(c => c.Client)
            .AsNoTracking()
            .AsQueryable();

        if (filter.Status.HasValue)
            query = query.Where(p => p.Status == filter.Status.Value);

        if (!string.IsNullOrWhiteSpace(filter.SearchField))
        {
            query = query.Where(p =>
                p.Order.User.FirstName.Contains(filter.SearchField) ||
                p.Order.User.LastName.Contains(filter.SearchField));
        }

        query = query.OrderByDescending(p => p.Id);

        if (filter.Limit > 0)
            query = query.Skip(filter.Offset >= 0 ? filter.Offset : 0).Take(filter.Limit);

        return await query.ToArrayAsync();
    }

    public async Task<OrderPayment?> Get(int id)
    {
        return await _context.OrderPayment
            .Include(p => p.Order)
                .ThenInclude(o => o.User)
            .Include(p => p.Order)
                .ThenInclude(o => o.Carrier)
            .Include(p => p.Order)
                .ThenInclude(o => o.Cargos)
                    .ThenInclude(c => c.Client)
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<OrderPayment?> Add(OrderPayment payment)
    {
        _context.OrderPayment.Add(payment);
        await _context.SaveChangesAsync();
        return payment;
    }

    public async Task<OrderPayment?> Update(OrderPayment payment)
    {
        var existing = await _context.OrderPayment
            .Include(p => p.Order)
            .ThenInclude(o => o.Cargos)
            .FirstOrDefaultAsync(p => p.Id == payment.Id);

        if (existing == null) return null;

        _context.Entry(existing).CurrentValues.SetValues(payment);
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<OrderPayment[]> GetUserPayments(int userId, PaymentStatus? status)
    {
        var query = _context.OrderPayment
            .Include(p => p.Order)
                .ThenInclude(o => o.Cargos)
            .Include(p => p.Order)
                .ThenInclude(o => o.User)
            .Where(p => p.Order.UserId == userId)
            .AsNoTracking()
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        return await query.ToArrayAsync();
    }
}
