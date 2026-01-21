using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.Storage.Repositories;

public class CargoRepository : ICargoRepository
{
    private readonly DataContext _context;
    
    public CargoRepository(DataContext context)
    {
        _context = context;
    }
    
    public async Task<Cargo[]> GetCargos(CargoFilter filter)
    {
        var query = _context.Cargos
            .Include(c => c.Client) // 🔹 ВАЖЛИВО
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchField))
        {
            query = query.Where(c => c.Description.Contains(filter.SearchField));
        }

        if (filter.IsActive.HasValue)
        {
            query = query.Where(c => c.IsActive == filter.IsActive.Value);
        }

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




    public async Task<Cargo?> Get(int id)
    {
        return await _context.Cargos
            .Include(c => c.Client)
            .FirstOrDefaultAsync(c => c.Id == id);
    }


    public async Task<Cargo?> Add(Cargo cargo)
    {
        _context.Cargos.Add(cargo);
        await _context.SaveChangesAsync();
        return cargo;
    }

    public async Task<Cargo?> Update(Cargo cargo)
    {
        var existing = await _context.Cargos.FindAsync(cargo.Id);
        if (existing == null) return null;

        _context.Entry(existing).CurrentValues.SetValues(cargo);

        try
        {
            await _context.SaveChangesAsync();
            return existing;
        }
        catch (DbUpdateConcurrencyException)
        {
            // Тут можна залогувати або кинути спеціальну помилку
            throw new InvalidOperationException("Цей вантаж вже був змінений іншим користувачем.");
        }
    }


    public async Task<Cargo?> Delete(int id)
    {
        var cargo = await _context.Cargos.FindAsync(id);
        if (cargo == null)
            return null;
        
        _context.Cargos.Remove(cargo);
        await _context.SaveChangesAsync();
        return cargo;
    }
    
}