using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Domain.Interfaces.Repositories;

public interface IOrderRepository
{
    Task<ResponseList<Order>> GetAll(OrderFilter filter, CancellationToken cancellationToken);
    ValueTask<Order?> GetById(int id, CancellationToken cancellationToken);

    void Add(Order order);
    void Update(Order order);
    void Delete(Order order);

    Task<ResponseList<Order>> GetOrdersWithoutCargos(CancellationToken cancellationToken);
}