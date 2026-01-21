using MuzoCRM.Domain.DTOs;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.Domain.Interfaces.Repositories;

public interface IClientRepository
{
    Task<(ClientWithCargoCount[] data, int totalCount)> GetClients(ClientFilter filter);
    Task<ClientWithCargoCount?> GetById(int id);

    Task<Client?> Add(Client client);
    Task<Client?> Update(Client client);
    Task<Client?> Delete(int id);
    Task<Client?> GetByPhone(string phone);
    Task<Client?> GetEntity(int id);

}