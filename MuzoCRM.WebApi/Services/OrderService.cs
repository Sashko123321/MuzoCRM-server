using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.WebApi.Requests;
using MuzoCRM.WebApi.Responces;
using MuzoCRM.WebApi.Responces.Base;
using System.Diagnostics;
using MuzoCRM.Telegram.Interfaces;

namespace MuzoCRM.WebApi.Services;

public class OrderService
{
    private readonly IOrderRepository _orderRepo;
    private readonly IUserRepository _userRepo;
    private readonly ICarrierRepository _carrierRepo;
    private readonly ICargoRepository _cargoRepo;
    private readonly IPaymentRepository _paymentRepo;
    private readonly ITelegramService _telegram;

    public OrderService(
        IOrderRepository orderRepo,
        IUserRepository userRepo,
        ICarrierRepository carrierRepo,
        ICargoRepository cargoRepo,
        IPaymentRepository paymentRepo,
        ITelegramService telegram)
    {
        _orderRepo = orderRepo;
        _userRepo = userRepo;
        _carrierRepo = carrierRepo;
        _cargoRepo = cargoRepo;
        _paymentRepo = paymentRepo;
        _telegram = telegram;
    }

    // ---------------- Get all with filter ----------------
    public async Task<PagedResponse<OrderResponce>> GetOrders(OrderFilter filter, int currentUserId, RoleType role)
    {
        filter.Limit = filter.Limit <= 0 ? 8 : filter.Limit;
        filter.Offset = filter.Offset < 0 ? 0 : filter.Offset;

        var stopwatch = Stopwatch.StartNew();

        // Чистимо "мертві" замовлення
        await _orderRepo.DeleteOrdersWithoutCargos();

        // Отримуємо сторінку замовлень
        IEnumerable<Order> ordersPage;
        if (role == RoleType.Admin)
        {
            ordersPage = await _orderRepo.GetOrders(filter);
        }
        else
        {
            ordersPage = (await _orderRepo.GetOrders(filter))
                .Where(o => o.UserId == currentUserId);
        }

        // Загальна кількість
        var filterForCount = new OrderFilter
        {
            SearchField = filter.SearchField,
            Status = filter.Status,
            Limit = 0,
            Offset = 0
        };
        IEnumerable<Order> allFiltered;
        if (role == RoleType.Admin)
        {
            allFiltered = await _orderRepo.GetOrders(filterForCount);
        }
        else
        {
            allFiltered = (await _orderRepo.GetOrders(filterForCount))
                .Where(o => o.UserId == currentUserId);
        }
        var totalCount = allFiltered.Count();

        stopwatch.Stop();

        return new PagedResponse<OrderResponce>
        {
            Data = ordersPage.Select(MapToResponce).ToList(),
            Page = (filter.Offset / filter.Limit) + 1,
            PageSize = ordersPage.Count(),
            TotalCount = totalCount,
            ElapsedMilliseconds = stopwatch.ElapsedMilliseconds
        };
    }

    // ---------------- Get by ID ----------------
    public async Task<OrderResponce?> GetOrderById(int id)
    {
        var order = await _orderRepo.Get(id);
        return order == null ? null : MapToResponce(order);
    }

    // ---------------- Create ----------------
    public async Task<OrderResponce> CreateOrder(int userId, OrderRequest request)
    {
        var user = await _userRepo.Get(userId);
        if (user == null || !user.IsActive) throw new Exception("Invalid user");

        var carrier = await _carrierRepo.Get(request.CarrierId);
        if (carrier == null || !carrier.IsActive)
            throw new Exception("Invalid carrier");

        var cargos = new List<Cargo>();
        foreach (var cargoId in request.CargoIds)
        {
            var cargo = await _cargoRepo.Get(cargoId);
            if (cargo == null || !cargo.IsActive)
                throw new Exception($"Invalid cargo {cargoId}");
            cargos.Add(cargo);
        }

        // 🔒 Блокуємо Carrier
        carrier.IsActive = false;
        carrier.UpdatedAt = TimeHelper.NowKyiv();
        await _carrierRepo.Update(carrier);

        // Активуємо Cargo
        foreach (var cargo in cargos)
        {
            cargo.IsActive = true;
            cargo.UpdatedAt = TimeHelper.NowKyiv();
            await _cargoRepo.Update(cargo);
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

        var createdOrder = await _orderRepo.Add(order);

        // Створюємо OrderPayment через репозиторій
        var payment = new OrderPayment
        {
            OrderId = createdOrder.Id,
            Percentage = 40,
            Status = PaymentStatus.Unpaid,
            Order = createdOrder
        };
        await _paymentRepo.Add(payment);

        return MapToResponce(createdOrder);
    }

    // ---------------- Update status ----------------
    public async Task<OrderResponce?> UpdateStatus(int id, OrderStatus status)
    {
        var order = await _orderRepo.Get(id);
        if (order == null) return null;

        order.Status = status;
        order.UpdatedAt = TimeHelper.NowKyiv();

        // Оновлюємо Carrier та Cargo залежно від статусу
        switch (status)
        {
            case OrderStatus.Pending:
                if (order.Carrier != null) order.Carrier.IsActive = false;
                foreach (var cargo in order.Cargos) cargo.IsActive = true;
                break;
            case OrderStatus.Accepted:
            case OrderStatus.InProgress:
                if (order.Carrier != null) order.Carrier.IsActive = false;
                foreach (var cargo in order.Cargos) cargo.IsActive = false;
                break;
            case OrderStatus.Completed:
                if (order.Carrier != null) order.Carrier.IsActive = true;
                foreach (var cargo in order.Cargos) cargo.IsActive = false;
                break;
            case OrderStatus.Cancelled:
                if (order.Carrier != null) order.Carrier.IsActive = true;
                foreach (var cargo in order.Cargos) cargo.IsActive = true;
                break;
        }

        // Оновлюємо через репозиторії
        if (order.Carrier != null)
        {
            order.Carrier.UpdatedAt = TimeHelper.NowKyiv();
            await _carrierRepo.Update(order.Carrier);
        }

        foreach (var cargo in order.Cargos)
        {
            cargo.UpdatedAt = TimeHelper.NowKyiv();
            var updatedCargo = await _cargoRepo.Update(cargo);
            if (updatedCargo != null && updatedCargo.TelegramMessageId.HasValue)
            {
                await _telegram.UpdateCargoAsync(updatedCargo);
            }
        }

        var updatedOrder = await _orderRepo.Update(order);
        return updatedOrder == null ? null : MapToResponce(updatedOrder);
    }

    // ---------------- Delete ----------------
    public async Task<OrderResponce?> DeleteOrder(int id)
    {
        var order = await _orderRepo.Get(id);
        if (order == null) return null;

        if (order.Carrier != null)
        {
            order.Carrier.IsActive = true;
            order.Carrier.UpdatedAt = TimeHelper.NowKyiv();
            await _carrierRepo.Update(order.Carrier);
        }

        foreach (var cargo in order.Cargos)
        {
            cargo.IsActive = true;
            cargo.UpdatedAt = TimeHelper.NowKyiv();
            await _cargoRepo.Update(cargo);
        }

        var deleted = await _orderRepo.Delete(id);
        return deleted == null ? null : MapToResponce(deleted);
    }

    // ---------------- Update payment status ----------------
    public async Task<OrderResponce?> UpdatePaymentStatus(int orderId, PaymentStatus paymentStatus, RoleType role)
    {
        if (role != RoleType.Admin)
            throw new UnauthorizedAccessException("Only admin can change payment status");

        var order = await _orderRepo.Get(orderId);
        if (order == null) return null;

        order.UpdatedAt = TimeHelper.NowKyiv();
        var updated = await _orderRepo.Update(order);
        return updated == null ? null : MapToResponce(updated);
    }

    // ---------------- Helper ----------------
    private OrderResponce MapToResponce(Order order)
    {
        var userName = order.User != null 
            ? $"{order.User.FirstName} {order.User.LastName}" 
            : "-";

        var carrierName = order.Carrier?.Name ?? "-";

        var cargoIds = order.Cargos?.Select(c => c.Id).ToList() ?? new List<int>();

        var total = order.Cargos != null
            ? order.Cargos
                .GroupBy(c => c.Currency)
                .ToDictionary(g => g.Key, g => g.Sum(c => c.Price))
            : new Dictionary<Currency, decimal>();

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
