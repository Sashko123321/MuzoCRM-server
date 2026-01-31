using Microsoft.Extensions.Logging;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using PowerUp.Domain.Responses;
using MuzoCRM.Domain.DTOs;
using MuzoCRM.Domain.Interfaces;
using MuzoCRM.WebApi;

namespace MuzoCRM.Application.Services.Clients;

public class ClientsService
{
    private readonly IClientRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ClientsService> _logger;

    public ClientsService(IClientRepository repository, IUnitOfWork unitOfWork, ILogger<ClientsService> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    // Отримати всіх клієнтів
    public async Task<ResponseList<ClientResponse>> GetClients(ClientFilter filter, CancellationToken cancellationToken)
    {
        try
        {
            filter.Limit = filter.Limit <= 0 ? 8 : filter.Limit;
            filter.Offset = filter.Offset < 0 ? 0 : filter.Offset;

            var clients = await _repository.GetAll(filter, cancellationToken);

            _logger.LogInformation("Отримано {Count} клієнтів з фільтром {@Filter}", clients, filter);

            return clients.ToResponseList(MapToResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні клієнтів з фільтром {@Filter}", filter);
            throw;
        }
    }

    public async Task<ClientResponse?> GetClientById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var client = await _repository.GetById(id, cancellationToken);
            if (client == null)
            {
                _logger.LogWarning("Клієнт з id {ClientId} не знайдений", id);
                return null;
            }

            _logger.LogInformation("Отримано клієнта id {ClientId}", id);

            return MapToResponse(client);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні клієнта id {ClientId}", id);
            throw;
        }
    }


    public async Task<ClientResponse> AddClient(ClientRequest request, CancellationToken cancellationToken)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(request.Phone))
            {
                var existing = await _repository.GetByPhone(request.Phone, cancellationToken);
                if (existing != null)
                {
                    _logger.LogWarning("Спроба додати клієнта з існуючим телефоном {Phone}", request.Phone);
                    throw new InvalidOperationException($"Client with phone {request.Phone} already exists.");
                }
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
                UpdatedAt = TimeHelper.NowKyiv()
            };

            _repository.Add(client);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Додано нового клієнта id {ClientId}", client.Id);

            return MapToResponse(new ClientWithCargoCount { Client = client, CargoCount = client.Cargos.Count });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при додаванні клієнта {@Request}", request);
            throw;
        }
    }

    public async Task<ClientResponse?> UpdateClient(int id, ClientRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var client = await _repository.GetEntity(id, cancellationToken);
            if (client == null)
            {
                _logger.LogWarning("Спроба оновити неіснуючого клієнта id {ClientId}", id);
                return null;
            }

            if (!string.IsNullOrWhiteSpace(request.Phone) && request.Phone != client.Phone)
            {
                var existing = await _repository.GetByPhone(request.Phone, cancellationToken);
                if (existing != null)
                {
                    _logger.LogWarning("Спроба оновити клієнта id {ClientId} з телефоном, який вже існує {Phone}", id, request.Phone);
                    throw new InvalidOperationException($"Client with phone {request.Phone} already exists.");
                }
            }

            client.Name = request.Name ?? client.Name;
            client.Description = request.Description ?? client.Description;
            client.Status = request.Status;
            client.Type = request.Type;
            client.Email = request.Email ?? client.Email;
            client.Phone = request.Phone ?? client.Phone;
            client.UpdatedAt = TimeHelper.NowKyiv();

            _repository.Update(client);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Оновлено клієнта id {ClientId}", id);

            return MapToResponse(new ClientWithCargoCount { Client = client, CargoCount = client.Cargos.Count });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні клієнта id {ClientId} {@Request}", id, request);
            throw;
        }
    }

    public async Task<ClientResponse?> RemoveClient(int id, CancellationToken cancellationToken)
    {
        try
        {
            var client = await _repository.GetEntity(id, cancellationToken);
            if (client == null)
            {
                _logger.LogWarning("Спроба видалити неіснуючого клієнта id {ClientId}", id);
                return null;
            }

            _repository.Delete(client);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Видалено клієнта id {ClientId}", id);

            return MapToResponse(new ClientWithCargoCount { Client = client, CargoCount = client.Cargos.Count });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при видаленні клієнта id {ClientId}", id);
            throw;
        }
    }

    private ClientResponse MapToResponse(ClientWithCargoCount clientWithCargo)
    {
        return new ClientResponse
        {
            Id = clientWithCargo.Client.Id,
            Name = clientWithCargo.Client.Name,
            Description = clientWithCargo.Client.Description,
            Status = clientWithCargo.Client.Status,
            Type = clientWithCargo.Client.Type,
            Email = clientWithCargo.Client.Email,
            Phone = clientWithCargo.Client.Phone,
            CargoCount = clientWithCargo.CargoCount
        };
    }

}
