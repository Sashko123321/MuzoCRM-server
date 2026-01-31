using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Domain.Interfaces.Repositories;

public interface ICargoRepository
{
    Task<ResponseList<Cargo>> GetAll(CargoFilter filter, CancellationToken cancellationToken);

    ValueTask<Cargo?> GetById( int id, CancellationToken cancellationToken);

    void Add(Cargo cargo);
    void Update(Cargo cargo);
    void Delete(Cargo cargo);
}