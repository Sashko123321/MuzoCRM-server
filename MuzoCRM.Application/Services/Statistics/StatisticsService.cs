using Microsoft.Extensions.Logging;
using MuzoCRM.Domain.Interfaces;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.WebApi;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Application.Services.Statistics;

public class StatisticsService
{
    private readonly IOrderRepository _orderRepo;
    private readonly ICargoRepository _cargoRepo;
    private readonly ICarrierRepository _carrierRepo;
    private readonly ILogger<StatisticsService> _logger;

    public StatisticsService(
        IOrderRepository orderRepo,
        ICargoRepository cargoRepo,
        ICarrierRepository carrierRepo,
        ILogger<StatisticsService> logger)
    {
        _orderRepo = orderRepo;
        _cargoRepo = cargoRepo;
        _carrierRepo = carrierRepo;
        _logger = logger;
    }

    public async Task<OrderCountResponse> GetOrderStats(int userId, RoleType role, CancellationToken cancellationToken)
    {
        var orders = await GetOrdersFiltered(userId, role, null, cancellationToken);

        var total = orders.Length;
        var completed = orders.Count(o => o.Status == OrderStatus.Completed);
        var canceled = orders.Count(o => o.Status == OrderStatus.Cancelled);
        var inProgress = orders.Count(o => o.Status == OrderStatus.InProgress);

        _logger.LogInformation("[GetOrderStats] Total={Total}, Completed={Completed}, Canceled={Canceled}, InProgress={InProgress}",
            total, completed, canceled, inProgress);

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

    public async Task<List<OrderShortResponse>> GetOrdersLastWeekByStatus(int userId, RoleType role, OrderStatus status, CancellationToken cancellationToken)
    {
        var weekAgo = TimeHelper.NowKyiv().AddDays(-7).Date;

        var orders = await GetOrdersFiltered(userId, role, status, cancellationToken);

        var filtered = orders
            .Where(o => o.CreatedAt.ToLocalTime().Date >= weekAgo)
            .Select(o => new OrderShortResponse
            {
                Id = o.Id,
                CargosDescription = o.Cargos.Select(c => c.Description).ToList(),
                StatusOrder = o.Status.ToString(),
                CreatedAt = o.CreatedAt
            })
            .ToList();

        _logger.LogInformation("[GetOrdersLastWeekByStatus] Status={Status}, FilteredCount={Count}", status, filtered.Count);

        return filtered;
    }



    public async Task<List<WeeklyActivityResponse>> GetWeeklyActivityAsync(int userId, RoleType role, CancellationToken cancellationToken)
    {
        var nowKyiv = TimeHelper.NowKyiv().Date;
        var fromDateKyiv = nowKyiv.AddDays(-6);

        var orders = await GetOrdersFiltered(userId, role, null, cancellationToken);
        orders = orders.Where(o => o.CreatedAt.ToLocalTime().Date >= fromDateKyiv).ToArray();

        _logger.LogInformation("[GetWeeklyActivityAsync] OrdersAfterDateFilter={Count}", orders.Length);

        var grouped = orders
            .GroupBy(o => o.CreatedAt.ToLocalTime().Date)
            .ToDictionary(g => g.Key, g => new
            {
                Completed = g.Count(x => x.Status == OrderStatus.Completed),
                Canceled = g.Count(x => x.Status == OrderStatus.Cancelled)
            });

        foreach (var kv in grouped)
        {
            _logger.LogInformation("[GetWeeklyActivityAsync] Date={Date}, Completed={Completed}, Canceled={Canceled}",
                kv.Key, kv.Value.Completed, kv.Value.Canceled);
        }

        return Enumerable.Range(0, 7)
            .Select(i =>
            {
                var date = fromDateKyiv.AddDays(i);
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

    public async Task<List<RecentOrderResponse>> GetRecentOrdersAsync(int userId, RoleType role, CancellationToken cancellationToken)
    {
        var orders = (await GetOrdersFiltered(userId, role, null, cancellationToken))
            .OrderByDescending(o => o.CreatedAt)
            .Take(5)
            .Select(o => new RecentOrderResponse
            {
                Id = o.Id,
                Status = o.Status,
                CarrierName = o.Carrier?.Name ?? "-",
                CreatedAt = o.CreatedAt
            })
            .ToList();

        _logger.LogInformation("[GetRecentOrdersAsync] Count={Count}", orders.Count);

        return orders;
    }

    public async Task<CargoCountResponse> GetCargoStats(int userId, RoleType role, CancellationToken cancellationToken)
    {
        var cargos = await _cargoRepo.GetAll(new CargoFilter { Limit = 0 }, cancellationToken);
        var total = cargos.TotalCount;
        var active = cargos.Items.Count(c => c.IsActive);

        _logger.LogInformation("[GetCargoStats] Total={Total}, Active={Active}", total, active);

        return new CargoCountResponse
        {
            TotalCountCargos = total,
            ActiveCount = active,
            InactiveCount = total - active
        };
    }

    public async Task<CarrierCountResponse> GetCarrierStats(int userId, RoleType role, CancellationToken cancellationToken)
    {
        var carriers = await _carrierRepo.GetAll(new CarrierFilter { Limit = 0 }, cancellationToken);
        var total = carriers.TotalCount;
        var active = carriers.Items.Count(c => c.IsActive);

        _logger.LogInformation("[GetCarrierStats] Total={Total}, Active={Active}", total, active);

        return new CarrierCountResponse
        {
            TotalCountCarrier = total,
            ActiveCount = active,
            InactiveCount = total - active
        };
    }

    private async Task<Order[]> GetOrdersFiltered(
        int userId,
        RoleType role,
        OrderStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        var filter = new OrderFilter
        {
            Limit = int.MaxValue
        };

        if (status.HasValue)
            filter.Status = status;

        var ordersResponse = await _orderRepo.GetAll(filter, cancellationToken);
        var ordersList = ordersResponse.Items.ToList();

        _logger.LogInformation("[GetOrdersFiltered] UserId={UserId}, Role={Role}, Status={Status}, TotalOrdersFromDB={Count}",
            userId, role, status, ordersList.Count);

        if (role == RoleType.User)
            ordersList = ordersList.Where(o => o.UserId == userId).ToList();

        _logger.LogInformation("[GetOrdersFiltered] OrdersAfterRoleFilter={Count}", ordersList.Count);

        return ordersList.ToArray();
    }
}
