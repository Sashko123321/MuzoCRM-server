using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.WebApi.Requests.Payments;
using MuzoCRM.WebApi.Responces;

namespace MuzoCRM.WebApi.Services;

public class PaymentService
{
    private readonly IPaymentRepository _paymentRepo;
    private readonly IOrderRepository _orderRepo;

    public PaymentService(IPaymentRepository paymentRepo, IOrderRepository orderRepo)
    {
        _paymentRepo = paymentRepo;
        _orderRepo = orderRepo;
    }

    // ---------------- Отримати всі платежі ----------------
    public async Task<OrderPaymentResponce[]> GetPayments(PaymentFilter filter)
    {
        var payments = await _paymentRepo.GetPayments(filter);
        return payments.Select(MapToResponce).ToArray();
    }

    // ---------------- Оновити статус платежу ----------------
    public async Task<OrderPaymentResponce?> UpdateStatus(int id, UpdatePaymentStatusRequest request)
    {
        var payment = await _paymentRepo.Get(id);
        if (payment == null) return null;

        payment.Status = request.Status;
        var updated = await _paymentRepo.Update(payment);
        return updated == null ? null : MapToResponce(updated);
    }

    // ---------------- Оновити відсоток платежу ----------------
    public async Task<OrderPaymentResponce?> UpdatePercentage(int id, UpdatePaymentPercentageRequest request)
    {
        var payment = await _paymentRepo.Get(id);
        if (payment == null) return null;

        payment.Percentage = request.Percentage;
        var updated = await _paymentRepo.Update(payment);
        return updated == null ? null : MapToResponce(updated);
    }

    // ---------------- Отримати загальну суму по користувачу ----------------
    public async Task<UserTotalPaymentResponse?> GetTotalPaymentsByUser(int userId, PaymentStatus? status)
    {
        var payments = await _paymentRepo.GetUserPayments(userId, status);
        if (!payments.Any()) return null;

        var user = payments.First().Order.User;

        var totalByCurrency = payments
            .SelectMany(p => p.Order.Cargos.Select(c => new
            {
                Currency = c.Currency.ToString(),
                Amount = c.Price * (p.Order.Percentage / 100m) * (p.Percentage / 100m)
            }))
            .GroupBy(x => x.Currency)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));

        return new UserTotalPaymentResponse
        {
            UserId = user.Id,
            UserName = $"{user.FirstName} {user.LastName}",
            TotalByCurrency = totalByCurrency
        };
    }

    // ---------------- HELPER: Мапінг OrderPayment -> Response ----------------
    private OrderPaymentResponce MapToResponce(OrderPayment payment)
    {
        var order = payment.Order;
        if (order == null) return null!; // або кинь більш дружню помилку

        var amountByCurrency = order.Cargos?
            .GroupBy(c => c.Currency)
            .ToDictionary(
                g => g.Key.ToString(),
                g => g.Sum(c => c.Price) * (order.Percentage / 100m)
            ) ?? new Dictionary<string, decimal>();

        var finalAmount = amountByCurrency
            .ToDictionary(kv => kv.Key, kv => kv.Value * (payment.Percentage / 100m));

        string clientName = order.Cargos?.FirstOrDefault()?.Client?.Name ?? "-";
        string carrierName = order.Carrier?.Name ?? "-";
        string userName = order.User != null ? $"{order.User.FirstName} {order.User.LastName}" : "-";

        return new OrderPaymentResponce
        {
            Id = payment.Id,
            OrderId = order.Id,
            UserId = order.UserId,
            UserName = userName,
            ClientName = clientName,
            CarrierId = order.CarrierId,
            CarrierName = carrierName,
            CargoIds = order.Cargos?.Select(c => c.Id).ToList() ?? new List<int>(),
            AmountByCurrency = amountByCurrency,
            Percentage = payment.Percentage,
            FinalAmount = finalAmount,
            Status = payment.Status
        };
    }

}
