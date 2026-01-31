using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Domain.Interfaces.Repositories;

public interface ICarrierRepository
{
    Task<ResponseList<Carrier>> GetAll(CarrierFilter filter, CancellationToken cancellationToken);
    ValueTask<Carrier?> GetById(int id, CancellationToken cancellationToken);

    void Add(Carrier carrier);
    void Update(Carrier carrier);
    void Delete(Carrier carrier);
}