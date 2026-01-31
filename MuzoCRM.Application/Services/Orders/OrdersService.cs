using Microsoft.Extensions.Logging;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using System.Diagnostics;
using MuzoCRM.Domain.Interfaces;
using MuzoCRM.Telegram.Interfaces;
using MuzoCRM.WebApi;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Application.Services.Orders;

public class OrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly IUserRepository _userRepo;
    private readonly ICarrierRepository _carrierRepo;
    private readonly ICargoRepository _cargoRepo;
    private readonly IPaymentRepository _paymentRepo;
    private readonly ITelegramService _telegram;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<OrderService> _logger;

    public OrderService(
        IOrderRepository orderRepo,
        IUserRepository userRepo,
        ICarrierRepository carrierRepo,
        ICargoRepository cargoRepo,
        IPaymentRepository paymentRepo,
        ITelegramService telegram,
        IUnitOfWork unitOfWork,
        ILogger<OrderService> logger)
    {
        _orderRepo = orderRepo;
        _userRepo = userRepo;
        _carrierRepo = carrierRepo;
        _cargoRepo = cargoRepo;
        _paymentRepo = paymentRepo;
        _telegram = telegram;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ResponseList<OrderResponce>> GetOrders(OrderFilter filter, int currentUserId, RoleType role, CancellationToken cancellationToken)
    {
        try
        {
            filter.Limit = filter.Limit <= 0 ? 8 : filter.Limit;
            filter.Offset = filter.Offset < 0 ? 0 : filter.Offset;

            var emptyOrders = await _orderRepo.GetOrdersWithoutCargos(cancellationToken);
            foreach (var order in emptyOrders.Items)
            {
                _orderRepo.Delete(order);
            }

            var allOrders = await _orderRepo.GetAll(filter, cancellationToken);

            var filteredOrders = allOrders.Items
                .Where(o => role == RoleType.Admin || o.UserId == currentUserId)
                .ToList();

            _logger.LogInformation("Отримано {Count} замовлень для користувача {UserId} з роллю {Role}", filteredOrders.Count, currentUserId, role);

            return new ResponseList<OrderResponce>
            {
                Items = filteredOrders.Select(MapToResponce).ToList(),
                TotalCount = filteredOrders.Count,
                Limit = filter.Limit,
                Offset = filter.Offset,
                Page = filter.Limit > 0 ? filter.Offset / filter.Limit : 1
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні замовлень користувача {UserId} з роллю {Role}", currentUserId, role);
            throw;
        }
    }

    public async Task<OrderResponce?> GetOrderById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var order = await _orderRepo.GetById(id, cancellationToken);
            if (order == null)
            {
                _logger.LogWarning("Замовлення id {OrderId} не знайдено", id);
                return null;
            }

            _logger.LogInformation("Отримано замовлення id {OrderId}", id);
            return MapToResponce(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні замовлення id {OrderId}", id);
            throw;
        }
    }

    public async Task<OrderResponce> CreateOrder(int userId, OrderRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepo.GetById(userId, cancellationToken);
            if (user == null || !user.IsActive) throw new Exception("Invalid user");

            var carrier = await _carrierRepo.GetById(request.CarrierId, cancellationToken);
            if (carrier == null || !carrier.IsActive) throw new Exception("Invalid carrier");

            var cargos = new List<Cargo>();
            foreach (var cargoId in request.CargoIds)
            {
                var cargo = await _cargoRepo.GetById(cargoId, cancellationToken);
                if (cargo == null || !cargo.IsActive) throw new Exception($"Invalid cargo {cargoId}");
                cargos.Add(cargo);
            }

            carrier.IsActive = false;
            carrier.UpdatedAt = TimeHelper.NowKyiv();
            _carrierRepo.Update(carrier);

            foreach (var cargo in cargos)
            {
                cargo.IsActive = true;
                cargo.UpdatedAt = TimeHelper.NowKyiv();
                _cargoRepo.Update(cargo);
            }

            var order = new Order
            {
                UserId = user.Id,
                CarrierId = carrier.Id,
                Cargos = cargos,
                Percentage = request.Percentage,
                CommissionFor = request.CommissionFor,
                Status = OrderStatus.Pending,
                CreatedAt = TimeHelper.NowKyiv()
            };

            _orderRepo.Add(order);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Створено замовлення id {OrderId} для користувача {UserId}", order.Id, userId);

            var payment = new OrderPayment
            {
                OrderId = order.Id,
                Percentage = 40,
                Status = PaymentStatus.Unpaid,
                Order = order
            };

            _paymentRepo.Add(payment);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return MapToResponce(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при створенні замовлення для користувача {UserId} {@Request}", userId, request);
            throw;
        }
    }

    public async Task<OrderResponce?> UpdateStatus(int id, OrderStatus status, CancellationToken cancellationToken)
    {
        try
        {
            var order = await _orderRepo.GetById(id, cancellationToken);
            if (order == null)
            {
                _logger.LogWarning("Спроба оновити статус неіснуючого замовлення id {OrderId}", id);
                return null;
            }

            order.Status = status;
            order.UpdatedAt = TimeHelper.NowKyiv();

            if (order.Carrier != null)
            {
                order.Carrier.IsActive = status switch
                {
                    OrderStatus.Pending => false,
                    OrderStatus.Accepted => false,
                    OrderStatus.InProgress => false,
                    OrderStatus.Completed => true,
                    OrderStatus.Cancelled => true,
                    _ => order.Carrier.IsActive
                };
                order.Carrier.UpdatedAt = TimeHelper.NowKyiv();
                _carrierRepo.Update(order.Carrier);
            }

            foreach (var cargo in order.Cargos)
            {
                cargo.IsActive = status switch
                {
                    OrderStatus.Pending => true,
                    OrderStatus.Accepted => false,
                    OrderStatus.InProgress => false,
                    OrderStatus.Completed => false,
                    OrderStatus.Cancelled => true,
                    _ => cargo.IsActive
                };
                cargo.UpdatedAt = TimeHelper.NowKyiv();
                _cargoRepo.Update(cargo);
                if (cargo.TelegramMessageId.HasValue)
                    await _telegram.UpdateCargoAsync(cargo);
            }

            _orderRepo.Update(order);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Оновлено статус замовлення id {OrderId} на {Status}", id, status);

            return MapToResponce(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні статусу замовлення id {OrderId} на {Status}", id, status);
            throw;
        }
    }

    public async Task<OrderResponce?> DeleteOrder(int id, CancellationToken cancellationToken)
    {
        try
        {
            var order = await _orderRepo.GetById(id, cancellationToken);
            if (order == null)
            {
                _logger.LogWarning("Спроба видалити неіснуюче замовлення id {OrderId}", id);
                return null;
            }

            if (order.Carrier != null)
            {
                order.Carrier.IsActive = true;
                order.Carrier.UpdatedAt = TimeHelper.NowKyiv();
                _carrierRepo.Update(order.Carrier);
            }

            foreach (var cargo in order.Cargos)
            {
                cargo.IsActive = true;
                cargo.UpdatedAt = TimeHelper.NowKyiv();
                _cargoRepo.Update(cargo);
            }

            _orderRepo.Delete(order);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Видалено замовлення id {OrderId}", id);

            return MapToResponce(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при видаленні замовлення id {OrderId}", id);
            throw;
        }
    }

    public async Task<OrderResponce?> UpdatePaymentStatus(int orderId, PaymentStatus paymentStatus, RoleType role, CancellationToken cancellationToken)
    {
        try
        {
            if (role != RoleType.Admin)
                throw new UnauthorizedAccessException("Only admin can change payment status");

            var order = await _orderRepo.GetById(orderId, cancellationToken);
            if (order == null)
            {
                _logger.LogWarning("Спроба оновити статус платежу для неіснуючого замовлення id {OrderId}", orderId);
                return null;
            }

            order.UpdatedAt = TimeHelper.NowKyiv();
            _orderRepo.Update(order);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Оновлено статус платежу замовлення id {OrderId} на {PaymentStatus}", orderId, paymentStatus);

            return MapToResponce(order);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні статусу платежу замовлення id {OrderId} на {PaymentStatus}", orderId, paymentStatus);
            throw;
        }
    }

    private OrderResponce MapToResponce(Order order)
    {
        var userName = order.User != null ? $"{order.User.FirstName} {order.User.LastName}" : "-";
        var carrierName = order.Carrier?.Name ?? "-";
        var cargoIds = order.Cargos?.Select(c => c.Id).ToList() ?? new List<int>();
        var total = order.Cargos?.GroupBy(c => c.Currency)
            .ToDictionary(g => g.Key, g => g.Sum(c => c.Price)) ?? new Dictionary<Currency, decimal>();

        return new OrderResponce
        {
            Id = order.Id,
            Status = order.Status,
            Percentage = order.Percentage,
            CommissionFor = order.CommissionFor,
            UserId = order.UserId,
            UserName = userName,
            CarrierId = order.CarrierId,
            CarrierName = carrierName,
            CargoIds = cargoIds,
            Total = total
        };
    }
}
