using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.WebApi.Responces;

namespace MuzoCRM.WebApi.Services;

public class StatisticsService
{
    private readonly IOrderRepository _orderRepo;
    private readonly ICargoRepository _cargoRepo;
    private readonly ICarrierRepository _carrierRepo;

    public StatisticsService(
        IOrderRepository orderRepo,
        ICargoRepository cargoRepo,
        ICarrierRepository carrierRepo)
    {
        _orderRepo = orderRepo;
        _cargoRepo = cargoRepo;
        _carrierRepo = carrierRepo;
    }

    // ---------------- Orders Statistics ----------------
    public async Task<OrderCountResponse> GetOrderStats(int userId, RoleType role)
    {
        var orders = await GetOrdersFiltered(userId, role);

        var total = orders.Length;
        var completed = orders.Count(o => o.Status == OrderStatus.Completed);
        var canceled = orders.Count(o => o.Status == OrderStatus.Cancelled);
        var inProgress = orders.Count(o => o.Status == OrderStatus.InProgress);

        double efficiency = total > 0 ? (double)completed / total * 100 : 0;

        return new OrderCountResponse
        {
            TotalCountOrders = total,
            CompletedCount = completed,
            CanceledCount = canceled,
            InProgressCount = inProgress,
            EfficiencyPercent = Math.Round(efficiency, 2)
        };
    }

    public async Task<List<OrderShortResponse>> GetCompletedOrdersLastWeek(int userId, RoleType role)
        => await GetOrdersByStatusLastWeek(userId, role, OrderStatus.Completed);

    public async Task<List<OrderShortResponse>> GetCancelledOrdersLastWeek(int userId, RoleType role)
        => await GetOrdersByStatusLastWeek(userId, role, OrderStatus.Cancelled);

    private async Task<List<OrderShortResponse>> GetOrdersByStatusLastWeek(int userId, RoleType role, OrderStatus status)
    {
        var weekAgo = TimeHelper.NowKyiv().AddDays(-7);

        var orders = (await GetOrdersFiltered(userId, role))
            .Where(o => o.Status == status && o.CreatedAt >= weekAgo)
            .Select(o => new OrderShortResponse
            {
                Id = o.Id,
                CargosDescription = o.Cargos.Select(c => c.Description).ToList(),
                StatusOrder = o.Status.ToString(),
                CreatedAt = o.CreatedAt
            })
            .ToList();

        return orders;
    }

    // ---------------- Cargo Statistics ----------------
    public async Task<CargoCountResponse> GetCargoStats(int userId, RoleType role)
    {
        var cargos = await _cargoRepo.GetCargos(new CargoFilter { Limit = 0 });
        var total = cargos.Length;
        var active = cargos.Count(c => c.IsActive);

        return new CargoCountResponse
        {
            TotalCountCargos = total,
            ActiveCount = active,
            InactiveCount = total - active
        };
    }

    // ---------------- Carrier Statistics ----------------
    public async Task<CarrierCountResponse> GetCarrierStats(int userId, RoleType role)
    {
        var carriers = await _carrierRepo.GetCarriers(new CarrierFilter { Limit = 0 });
        var total = carriers.Length;
        var active = carriers.Count(c => c.IsActive);

        return new CarrierCountResponse
        {
            TotalCountCarrier = total,
            ActiveCount = active,
            InactiveCount = total - active
        };
    }

    // ---------------- Weekly Activity ----------------
    public async Task<List<WeeklyActivityResponse>> GetWeeklyActivityAsync(int userId, RoleType role)
    {
        var fromDate = TimeHelper.NowKyiv().Date.AddDays(-6);
        var orders = await GetOrdersFiltered(userId, role);

        var grouped = orders
            .Where(o => o.CreatedAt.Date >= fromDate)
            .GroupBy(o => o.CreatedAt.Date)
            .ToDictionary(g => g.Key, g => new
            {
                Completed = g.Count(x => x.Status == OrderStatus.Completed),
                Canceled = g.Count(x => x.Status == OrderStatus.Cancelled)
            });

        return Enumerable.Range(0, 7)
            .Select(i =>
            {
                var date = fromDate.AddDays(i);
                grouped.TryGetValue(date, out var counts);
                return new WeeklyActivityResponse
                {
                    Date = date,
                    CompletedCount = counts?.Completed ?? 0,
                    CanceledCount = counts?.Canceled ?? 0
                };
            })
            .ToList();
    }

    // ---------------- Recent Orders ----------------
    public async Task<List<RecentOrderResponse>> GetRecentOrdersAsync(int userId, RoleType role)
    {
        var orders = (await GetOrdersFiltered(userId, role))
            .OrderByDescending(o => o.CreatedAt)
            .Take(5)
            .Select(o => new RecentOrderResponse
            {
                Id = o.Id,
                Status = o.Status,
                CarrierName = o.Carrier.Name,
                CreatedAt = o.CreatedAt
            })
            .ToList();

        return orders;
    }

    // ---------------- Helper ----------------
    private async Task<Order[]> GetOrdersFiltered(int userId, RoleType role)
    {
        var filter = new OrderFilter { Limit = 0 };
        var orders = await _orderRepo.GetOrders(filter);

        if (role == RoleType.User)
            orders = orders.Where(o => o.UserId == userId).ToArray();

        return orders;
    }
}
