using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.DTOs;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;


namespace MuzoCRM.Storage.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly DataContext _context;

    public ClientRepository(DataContext context)
    {
        _context = context;
    }

    public async Task<(ClientWithCargoCount[] data, int totalCount)> GetClients(ClientFilter filter)
    {
        var query = _context.Clients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchField))
            query = query.Where(c => c.Name.Contains(filter.SearchField));

        if (filter.Status.HasValue)
            query = query.Where(c => c.Status == filter.Status.Value);

        if (filter.Type.HasValue)
            query = query.Where(c => c.Type == filter.Type.Value);

        var totalCount = await query.CountAsync();

        if (filter.Limit > 0)
        {
            query = query
                .OrderByDescending(c => c.Id)
                .Skip(filter.Offset)
                .Take(filter.Limit);
        }
        else
        {
            query = query.OrderByDescending(c => c.Id);
        }

        var data = await query
            .Select(c => new ClientWithCargoCount
            {
                Client = c,
                CargoCount = c.Cargos.Count()
            })
            .ToArrayAsync();

        return (data, totalCount);
    }

    public async Task<ClientWithCargoCount?> GetById(int id)
    {
        return await _context.Clients
            .Where(c => c.Id == id)
            .Select(c => new ClientWithCargoCount
            {
                Client = c,
                CargoCount = c.Cargos.Count()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<Client?> Add(Client client)
    {
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
        return client;
    }

    public async Task<Client?> Update(Client client)
    {
        var existing = await _context.Clients.FindAsync(client.Id);
        if (existing == null) return null;

        _context.Entry(existing).CurrentValues.SetValues(client);

        try
        {
            await _context.SaveChangesAsync();
            return existing;
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new InvalidOperationException("Цей клієнт вже був змінений іншим користувачем.");
        }
    }


    public async Task<Client?> Delete(int id)
    {
        var client = await _context.Clients.FindAsync(id);
        if (client == null) return null;

        _context.Clients.Remove(client);
        await _context.SaveChangesAsync();
        return client;
    }

    public async Task<Client?> GetByPhone(string phone)
    {
        return await _context.Clients.FirstOrDefaultAsync(c => c.Phone == phone);
    }
    public async Task<Client?> GetEntity(int id)
    {
        return await _context.Clients
            .FirstOrDefaultAsync(c => c.Id == id);
    }

}
