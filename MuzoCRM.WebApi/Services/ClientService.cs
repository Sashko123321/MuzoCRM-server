using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.WebApi.Requests;
using MuzoCRM.WebApi.Responces;
using MuzoCRM.WebApi.Responces.Base;

namespace MuzoCRM.WebApi.Services;

public class ClientService
{
    private readonly IClientRepository _repository;
    private readonly ILogger<ClientService> _logger;

    public ClientService(IClientRepository repository, ILogger<ClientService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<PagedResponse<ClientResponse>> GetClients(ClientFilter filter)
    {
        filter.Limit = filter.Limit == 0 ? 8 : filter.Limit;
        filter.Offset = filter.Offset < 0 ? 0 : filter.Offset;

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        var (items, totalCount) = await _repository.GetClients(filter);

        stopwatch.Stop();

        return new PagedResponse<ClientResponse>
        {
            Data = items.Select(x => new ClientResponse
            {
                Id = x.Client.Id,
                Name = x.Client.Name,
                Description = x.Client.Description,
                Status = x.Client.Status,
                Type = x.Client.Type,
                Email = x.Client.Email,
                Phone = x.Client.Phone,
                CargoCount = x.CargoCount
            }).ToList(),

            Page = (filter.Offset / filter.Limit) + 1,
            PageSize = items.Length,
            TotalCount = totalCount,
            ElapsedMilliseconds = stopwatch.ElapsedMilliseconds
        };
    }

    public async Task<ClientResponse?> GetClientById(int id)
    {
        var item = await _repository.GetById(id);
        if (item == null) return null;

        return new ClientResponse
        {
            Id = item.Client.Id,
            Name = item.Client.Name,
            Description = item.Client.Description,
            Status = item.Client.Status,
            Type = item.Client.Type,
            Email = item.Client.Email,
            Phone = item.Client.Phone,
            CargoCount = item.CargoCount
        };
    }


    
   public async Task<ClientResponse> AddClient(ClientRequest request)
{
    // Перевірка на дубль по телефону
    if (!string.IsNullOrWhiteSpace(request.Phone))
    {
        var existing = await _repository.GetByPhone(request.Phone);
        if (existing != null)
            throw new InvalidOperationException($"Client with phone {request.Phone} already exists.");
    }

    var client = new Client
    {
        Name = request.Name,
        Description = request.Description,
        Status = request.Status,
        Type = request.Type,
        Email = request.Email,
        Phone = request.Phone,
        CreatedAt = TimeHelper.NowKyiv(),
    };

    var created = await _repository.Add(client);

    return new ClientResponse
    {
        Id = created.Id,
        Name = created.Name,
        Description = created.Description,
        Status = created.Status,
        Type = created.Type,
        Email = created.Email,
        Phone = created.Phone,
        CargoCount = created.Cargos.Count
    };
}

public async Task<ClientResponse?> UpdateClient(int id, ClientRequest request)
{
    var client = await _repository.GetEntity(id);
    if (client == null) return null;

    if (!string.IsNullOrWhiteSpace(request.Phone) && request.Phone != client.Phone)
    {
        var existing = await _repository.GetByPhone(request.Phone);
        if (existing != null)
            throw new InvalidOperationException($"Client with phone {request.Phone} already exists.");
    }

    client.Name = request.Name ?? client.Name;
    client.Description = request.Description ?? client.Description;
    client.Status = request.Status;
    client.Type = request.Type;
    client.Email = request.Email ?? client.Email;
    client.Phone = request.Phone ?? client.Phone;
    client.UpdatedAt = TimeHelper.NowKyiv();

    Client? updated;

    try
    {
        updated = await _repository.Update(client);
        if (updated == null) return null;
    }
    catch (InvalidOperationException ex)
    {
        _logger.LogWarning("Concurrency conflict while updating Client {ClientId}: {Message}", id, ex.Message);
        throw;
    }

    return new ClientResponse
    {
        Id = updated.Id,
        Name = updated.Name,
        Description = updated.Description,
        Status = updated.Status,
        Type = updated.Type,
        Email = updated.Email,
        Phone = updated.Phone,
        CargoCount = updated.Cargos.Count // або 0, якщо не підвантажуємо
    };
}




    public async Task<ClientResponse?> RemoveClient(int id)
    {
        var client = await _repository.Delete(id);
        if (client == null) return null;

        return new ClientResponse
        {
            Id = client.Id,
            Name = client.Name,
            Description = client.Description,
            Status = client.Status,
            Type = client.Type,
            Email = client.Email,
            Phone = client.Phone,
            CargoCount = client.Cargos.Count
        };
    }
}