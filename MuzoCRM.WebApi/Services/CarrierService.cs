using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.WebApi.Requests;
using MuzoCRM.WebApi.Responces;
using MuzoCRM.WebApi.Responces.Base;

namespace MuzoCRM.WebApi.Services;

public class CarrierService
{
    private readonly ICarrierRepository _repository;
    private readonly ILogger<CarrierService> _logger;

    public CarrierService(ICarrierRepository repository, ILogger<CarrierService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<PagedResponse<CarrierResponce>> GetCarriers(CarrierFilter filter)
    {
        filter.Limit = filter.Limit == 0 ? 8 : filter.Limit;
        filter.Offset = filter.Offset < 0 ? 0 : filter.Offset;
        
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        
        // Тут отримуємо лише сторінку
        var carriersPage = await _repository.GetCarriers(filter);

        // Для totalCount робимо окремий запит без Skip/Take
        var filterForCount = new CarrierFilter
        {
            SearchField = filter.SearchField,
            IsActive = filter.IsActive,
            Limit = 0,
            Offset = 0
        };
        
        var allCarriersFiltered = await _repository.GetCarriers(filterForCount);
        var totalCount = allCarriersFiltered.Length;
        
        stopwatch.Stop();
        
        return new PagedResponse<CarrierResponce>
        {
            Data = carriersPage
                .Select(c => new CarrierResponce
                {
                    Id = c.Id,
                    Name = c.Name,
                    PhoneNumber = c.PhoneNumber,
                    Telegram = c.Telegram,
                    VehicleType = c.VehicleType,
                    MaxLoadKg = c.MaxLoadKg,
                    IsActive = c.IsActive,
                    FilesBase64 = c.FilesBase64,
                    Regions = c.Regions,

                })
                .ToList(),
            Page = (filter.Offset / filter.Limit) + 1,
            PageSize = carriersPage.Length,
            TotalCount = totalCount,
            ElapsedMilliseconds = stopwatch.ElapsedMilliseconds
        };
        
        
    }

    public async Task<CarrierResponce?> GetCarrierById(int id)
    {
        var carrier = await _repository.Get(id);
        if (carrier == null) return null;

        return new CarrierResponce
        {
            Id = carrier.Id,
            Name = carrier.Name,
            PhoneNumber = carrier.PhoneNumber,
            Telegram = carrier.Telegram,
            VehicleType = carrier.VehicleType,
            MaxLoadKg = carrier.MaxLoadKg,
            IsActive = carrier.IsActive,
            FilesBase64 = carrier.FilesBase64,
            Regions = carrier.Regions
        };
    }

    public async Task<CarrierResponce> AddCarrier(CarrierRequest request)
    {
        var carrier = new Carrier
        {
            Name = request.Name,
            PhoneNumber = request.PhoneNumber,
            Telegram = request.Telegram,
            VehicleType = request.VehicleType,
            MaxLoadKg = request.MaxLoadKg,
            IsActive = request.IsActive,
            FilesBase64 = request.FilesBase64,
            Regions = request.Regions,
            CreatedAt = TimeHelper.NowKyiv(),
        };

        var created = await _repository.Add(carrier);

        return new CarrierResponce
        {
            Id = created.Id,
            Name = created.Name,
            PhoneNumber = created.PhoneNumber,
            Telegram = created.Telegram,
            VehicleType = created.VehicleType,
            MaxLoadKg = created.MaxLoadKg,
            IsActive = created.IsActive,
            FilesBase64 = created.FilesBase64,
            Regions = created.Regions
            
        };
    }

    public async Task<CarrierResponce?> UpdateCarrier(int id, CarrierRequest request)
    {
        var carrier = await _repository.Get(id);
        if (carrier == null) return null;

        carrier.Name = request.Name;
        carrier.PhoneNumber = request.PhoneNumber;
        carrier.Telegram = request.Telegram;
        carrier.VehicleType = request.VehicleType;
        carrier.MaxLoadKg = request.MaxLoadKg;
        carrier.IsActive = request.IsActive;
        carrier.FilesBase64 = request.FilesBase64;
        carrier.Regions = request.Regions;
        carrier.UpdatedAt = TimeHelper.NowKyiv();

        Carrier? updated;

        try
        {
            updated = await _repository.Update(carrier);
            if (updated == null) return null;
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning("Concurrency conflict while updating Carrier {CarrierId}: {Message}", id, ex.Message);
            throw;
        }

        return new CarrierResponce
        {
            Id = updated.Id,
            Name = updated.Name,
            PhoneNumber = updated.PhoneNumber,
            Telegram = updated.Telegram,
            VehicleType = updated.VehicleType,
            MaxLoadKg = updated.MaxLoadKg,
            IsActive = updated.IsActive,
            FilesBase64 = updated.FilesBase64,
            Regions = updated.Regions
        };
    }

    public async Task<CarrierResponce?> UpdateActivity(int id, bool isActive)
    {
        var carrier = await _repository.Get(id);
        if (carrier == null) return null;

        carrier.IsActive = isActive;
        carrier.UpdatedAt = TimeHelper.NowKyiv();
        
        var updated = await _repository.Update(carrier);
        if (updated == null) return null;

        return new CarrierResponce
        {
            Id = updated.Id,
            Name = updated.Name,
            PhoneNumber = updated.PhoneNumber,
            Telegram = updated.Telegram,
            VehicleType = updated.VehicleType,
            MaxLoadKg = updated.MaxLoadKg,
            IsActive = updated.IsActive,
            FilesBase64 = updated.FilesBase64,
            Regions = updated.Regions
        };
    }

    public async Task<CarrierResponce?> RemoveCarrier(int id)
    {
        var deleted = await _repository.Delete(id);
        if (deleted == null) return null;

        return new CarrierResponce
        {
            Id = deleted.Id,
            Name = deleted.Name,
            PhoneNumber = deleted.PhoneNumber,
            Telegram = deleted.Telegram,
            VehicleType = deleted.VehicleType,
            MaxLoadKg = deleted.MaxLoadKg,
            IsActive = deleted.IsActive,
            FilesBase64 = deleted.FilesBase64,
            Regions = deleted.Regions
            
        };
    }
}