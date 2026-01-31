using Microsoft.Extensions.Logging;
using MuzoCRM.Domain.Interfaces;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Application.Services.Payments;

public class PaymentsService
{
    private readonly IPaymentRepository _paymentRepo;
    private readonly IOrderRepository _orderRepo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<PaymentsService> _logger;

    public PaymentsService(
        IPaymentRepository paymentRepo,
        IOrderRepository orderRepo,
        IUnitOfWork unitOfWork,
        ILogger<PaymentsService> logger)
    {
        _paymentRepo = paymentRepo;
        _orderRepo = orderRepo;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ResponseList<OrderPaymentResponce>> GetPayments(PaymentFilter filter, CancellationToken cancellationToken)
    {
        try
        {
            var payments = await _paymentRepo.GetAll(filter, cancellationToken);
            _logger.LogInformation("Отримано {Count} платежів з фільтром {@Filter}", payments.Items, filter);
            return payments.ToResponseList(MapToResponce);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні платежів з фільтром {@Filter}", filter);
            throw;
        }
    }


    public async Task<OrderPaymentResponce?> UpdateStatus(int id, UpdatePaymentStatusRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var payment = await _paymentRepo.GetById(id, cancellationToken);
            if (payment == null)
            {
                _logger.LogWarning("Спроба оновити статус неіснуючого платежу id {PaymentId}", id);
                return null;
            }

            payment.Status = request.Status;
            _paymentRepo.Update(payment);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Оновлено статус платежу id {PaymentId} на {Status}", id, request.Status);
            return MapToResponce(payment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні статусу платежу id {PaymentId} на {Status}", id, request.Status);
            throw;
        }
    }

    public async Task<OrderPaymentResponce?> UpdatePercentage(int id, UpdatePaymentPercentageRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var payment = await _paymentRepo.GetById(id, cancellationToken);
            if (payment == null)
            {
                _logger.LogWarning("Спроба оновити відсоток неіснуючого платежу id {PaymentId}", id);
                return null;
            }

            payment.Percentage = request.Percentage;
            _paymentRepo.Update(payment);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Оновлено відсоток платежу id {PaymentId} на {Percentage}", id, request.Percentage);
            return MapToResponce(payment);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні відсотка платежу id {PaymentId} на {Percentage}", id, request.Percentage);
            throw;
        }
    }

    public async Task<UserTotalPaymentResponse?> GetTotalPaymentsByUser(int userId, PaymentStatus? status, CancellationToken cancellationToken)
    {
        try
        {
            var paymentsList = await _paymentRepo.GetUserPayments(userId, status, cancellationToken);
            var payments = paymentsList.Items;

            if (!payments.Any())
            {
                _logger.LogInformation("У користувача id {UserId} немає платежів зі статусом {Status}", userId, status);
                return null;
            }

            var user = payments.First().Order.User;

            var totalByCurrency = payments
                .SelectMany(p => p.Order.Cargos.Select(c => new
                {
                    Currency = c.Currency.ToString(),
                    Amount = c.Price * (p.Order.Percentage / 100m) * (p.Percentage / 100m)
                }))
                .GroupBy(x => x.Currency)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));

            _logger.LogInformation("Обчислено суму платежів для користувача {UserId} зі статусом {Status}", userId, status);

            return new UserTotalPaymentResponse
            {
                UserId = user.Id,
                UserName = $"{user.FirstName} {user.LastName}",
                TotalByCurrency = totalByCurrency
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при обчисленні сум платежів користувача {UserId} зі статусом {Status}", userId, status);
            throw;
        }
    }

    private OrderPaymentResponce MapToResponce(OrderPayment payment)
    {
        var order = payment.Order ?? throw new InvalidOperationException("Payment must have an order");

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
