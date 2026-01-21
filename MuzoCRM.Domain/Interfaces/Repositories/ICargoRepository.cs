using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.Domain.Interfaces.Repositories;

public interface ICargoRepository
{
    Task<Cargo[]> GetCargos(CargoFilter filter);
    Task<Cargo?> Get(int id);
    Task<Cargo?> Add(Cargo cargo);
    Task<Cargo?> Update(Cargo cargo);
    Task<Cargo?> Delete(int id);
}