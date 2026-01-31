using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using System.Threading;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Domain.Interfaces.Repositories;

public interface IPaymentRepository
{
    Task<ResponseList<OrderPayment>> GetAll(PaymentFilter filter, CancellationToken cancellationToken = default);
    ValueTask<OrderPayment?> GetById(int id, CancellationToken cancellationToken = default);
    void Add(OrderPayment payment);
    void Update(OrderPayment payment);
    Task<ResponseList<OrderPayment>> GetUserPayments(int userId, PaymentStatus? status, CancellationToken cancellationToken = default);
}