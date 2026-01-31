using MuzoCRM.Domain.DTOs;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Domain.Interfaces.Repositories;

public interface IClientRepository
{
    Task<ResponseList<ClientWithCargoCount>> GetAll(ClientFilter filter, CancellationToken cancellationToken);
    Task<ClientWithCargoCount?> GetById(int id, CancellationToken cancellationToken);
    void Add(Client client);
    void Update(Client client);
    void Delete(Client client);
    Task<Client?> GetByPhone(string phone, CancellationToken cancellationToken);
    ValueTask<Client?> GetEntity(int id, CancellationToken cancellationToken);
}