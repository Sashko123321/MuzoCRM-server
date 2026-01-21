using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.Storage.Repositories;

public class CarrierRepository : ICarrierRepository
{
    private readonly DataContext _context;
    
    public CarrierRepository(DataContext context)
    {
        _context = context;
    }
    
    public async Task<Carrier[]> GetCarriers(CarrierFilter filter)
    {
        var query = _context.Carriers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchField))
        {
            query = query.Where(c => c.Name.Contains(filter.SearchField));
        }

        if (filter.IsActive.HasValue)
        {
            query = query.Where(c => c.IsActive == filter.IsActive.Value);
        }

        // Якщо Limit = 0 => беремо всі записи
        if (filter.Limit > 0)
        {
            query = query
                .OrderByDescending(c => c.Id)
                .Skip(filter.Offset >= 0 ? filter.Offset : 0)
                .Take(filter.Limit);
        }
        else
        {
            query = query.OrderByDescending(c => c.Id);
        }

        return await query.ToArrayAsync();
    }


    public async Task<Carrier?> Get(int id)
    {
        return await _context.Carriers.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Carrier?> Add(Carrier carrier)
    {
        _context.Carriers.Add(carrier);
        await _context.SaveChangesAsync();
        return carrier;
    }

    public async Task<Carrier?> Update(Carrier carrier)
    {
        var existing = await _context.Carriers.FindAsync(carrier.Id);
        if (existing == null) return null;

        _context.Entry(existing).CurrentValues.SetValues(carrier);

        try
        {
            await _context.SaveChangesAsync();
            return existing;
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException("Цей перевізник вже був змінений іншим користувачем.");
        }
    }

    public async Task<Carrier?> Delete(int id)
    {
        var carrier = await _context.Carriers.FindAsync(id);
        if (carrier == null)
            return null;
        
        _context.Carriers.Remove(carrier);
        await _context.SaveChangesAsync();
        return carrier;
    }
}