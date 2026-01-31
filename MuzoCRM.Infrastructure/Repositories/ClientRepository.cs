using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.DTOs;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.Infrastructure.Repositories.Base;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Infrastructure.Repositories;

public class ClientRepository : RepositoryBase<Client>, IClientRepository
{
    public ClientRepository(DataContext context) : base(context) { }
    
    public async Task<ResponseList<ClientWithCargoCount>> GetAll(ClientFilter filter, CancellationToken cancellationToken)
    {
        IQueryable<Client> query = Set<Client>();

        if (!string.IsNullOrWhiteSpace(filter.SearchField))
            query = query.Where(c => c.Name.Contains(filter.SearchField));

        if (filter.Status.HasValue)
            query = query.Where(c => c.Status == filter.Status.Value);

        if (filter.Type.HasValue)
            query = query.Where(c => c.Type == filter.Type.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        query = query.OrderByDescending(c => c.Id);

        if (filter.Limit > 0)
            query = query.Skip(filter.Offset).Take(filter.Limit);

        var items = await query
            .Select(c => new ClientWithCargoCount
            {
                Client = c,
                CargoCount = c.Cargos.Count()
            })
            .ToListAsync(cancellationToken);

        return new ResponseList<ClientWithCargoCount>
        {
            Items = items,
            TotalCount = totalCount,
            Limit = filter.Limit,
            Offset = filter.Offset,
            Page = filter.Limit > 0 ? filter.Offset / filter.Limit : 0
        };
    }
    
    public async Task<ClientWithCargoCount?> GetById(int id, CancellationToken cancellationToken)
    {
        return await Set<Client>()
            .Where(c => c.Id == id)
            .Select(c => new ClientWithCargoCount
            {
                Client = c,
                CargoCount = c.Cargos.Count()
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
    

    public async Task<Client?> GetByPhone(string phone, CancellationToken cancellationToken)
    {
        return await Set<Client>()
            .FirstOrDefaultAsync(c => c.Phone == phone, cancellationToken);
    }

    public async ValueTask<Client?> GetEntity(int id, CancellationToken cancellationToken)
    {
        return await Set<Client>()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }
    
    
    public void Add(Client client) => base.Add(client);
    public void Update(Client client) => base.Add(client);
    public void Delete(Client client) => base.Add(client);
    
}
