using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.Domain.Interfaces.Repositories;

public interface ICarrierRepository
{
    Task<Carrier[]> GetCarriers(CarrierFilter filter);
    Task<Carrier?> Get(int id);
    Task<Carrier?> Add(Carrier carrier);
    Task<Carrier?> Update(Carrier carrier);
    Task<Carrier?> Delete(int id);
}