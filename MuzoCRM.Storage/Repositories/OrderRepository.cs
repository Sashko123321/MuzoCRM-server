using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.Storage.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly DataContext _context;

    public OrderRepository(DataContext context)
    {
        _context = context;
    }

    // ---------------- GET ORDERS WITH FILTER ----------------
    public async Task<Order[]> GetOrders(OrderFilter filter)
    {
        var query = _context.Orders
            .Include(o => o.User)
            .Include(o => o.Carrier)
            .Include(o => o.Cargos)
            .AsNoTracking() // 🔹 Для швидкого читання
            .AsQueryable();

        if (filter.Status.HasValue)
            query = query.Where(o => o.Status == filter.Status.Value);

        if (!string.IsNullOrWhiteSpace(filter.SearchField))
        {
            query = query.Where(o =>
                o.User.FirstName.Contains(filter.SearchField) ||
                o.User.LastName.Contains(filter.SearchField));
        }

        query = query.OrderByDescending(o => o.Id);

        if (filter.Limit > 0)
            query = query.Skip(filter.Offset >= 0 ? filter.Offset : 0).Take(filter.Limit);

        return await query.ToArrayAsync();
    }

    // ---------------- GET BY ID ----------------
    public async Task<Order?> Get(int id)
    {
        return await _context.Orders
            .Include(o => o.User)
            .Include(o => o.Carrier)
            .Include(o => o.Cargos)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    // ---------------- ADD ----------------
    public async Task<Order?> Add(Order order)
    {
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    // ---------------- UPDATE ----------------
    public async Task<Order?> Update(Order order)
    {
        var existing = await _context.Orders
            .Include(o => o.Cargos)
            .Include(o => o.Carrier)
            .FirstOrDefaultAsync(o => o.Id == order.Id);

        if (existing == null)
            return null;

        // 🔹 Конкурентність (якщо RowVersion використовується)
        // _context.Entry(existing).OriginalValues["RowVersion"] = order.RowVersion;

        _context.Entry(existing).CurrentValues.SetValues(order);

        // 🔹 Оновлюємо Cargos, якщо вони є
        foreach (var cargo in order.Cargos)
        {
            var existingCargo = existing.Cargos.FirstOrDefault(c => c.Id == cargo.Id);
            if (existingCargo != null)
                _context.Entry(existingCargo).CurrentValues.SetValues(cargo);
        }

        // 🔹 Оновлюємо Carrier, якщо зміни
        if (order.Carrier != null && existing.Carrier != null)
        {
            _context.Entry(existing.Carrier).CurrentValues.SetValues(order.Carrier);
        }

        await _context.SaveChangesAsync();
        return existing;
    }

    // ---------------- DELETE ----------------
    public async Task<Order?> Delete(int id)
    {
        var order = await _context.Orders
            .Include(o => o.Carrier)
            .Include(o => o.Cargos)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null)
            return null;

        // 🔓 Активуємо Carrier і Cargos
        if (order.Carrier != null)
            order.Carrier.IsActive = true;

        foreach (var cargo in order.Cargos)
            cargo.IsActive = true;

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        return order;
    }

    // ---------------- DELETE ORDERS WITHOUT CARGOS ----------------
    public async Task<int> DeleteOrdersWithoutCargos()
    {
        var ordersToDelete = await _context.Orders
            .Include(o => o.Carrier)
            .Where(o => !o.Cargos.Any())
            .ToListAsync();

        if (!ordersToDelete.Any())
            return 0;

        foreach (var order in ordersToDelete)
        {
            if (order.Carrier != null)
                order.Carrier.IsActive = true;
        }

        _context.Orders.RemoveRange(ordersToDelete);

        try
        {
            return await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return 0;
        }
    }
}
