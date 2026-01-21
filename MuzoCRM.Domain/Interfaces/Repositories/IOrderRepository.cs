using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.Domain.Interfaces.Repositories;

public interface IOrderRepository
{
    Task<Order[]> GetOrders(OrderFilter filter);
    Task<Order?> Get(int id);
    Task<Order?> Add(Order order);
    Task<Order?> Update(Order order);
    Task<Order?> Delete(int id);
    Task<int> DeleteOrdersWithoutCargos();

}