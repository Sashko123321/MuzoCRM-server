using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;

namespace MuzoCRM.Domain.Interfaces.Repositories;

public interface IPaymentRepository
{
    Task<OrderPayment[]> GetPayments(PaymentFilter filter);
    Task<OrderPayment?> Get(int id);
    Task<OrderPayment?> Add(OrderPayment payment);
    Task<OrderPayment?> Update(OrderPayment payment);
    Task<OrderPayment[]> GetUserPayments(int userId, PaymentStatus? status);

}