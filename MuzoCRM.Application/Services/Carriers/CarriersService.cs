using Microsoft.Extensions.Logging;
using MuzoCRM.Domain.Interfaces;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.WebApi;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Application.Services.Carriers;

public class CarriersService
{
    private readonly ICarrierRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CarriersService> _logger;

    public CarriersService(
        ICarrierRepository repository, 
        IUnitOfWork unitOfWork, 
        ILogger<CarriersService> logger)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<ResponseList<CarrierResponce>> GetCarriers(CarrierFilter filter, CancellationToken cancellationToken)
    {
        try
        {
            filter.Limit = filter.Limit <= 0 ? 8 : filter.Limit;
            filter.Offset = filter.Offset < 0 ? 0 : filter.Offset;

            var carriersList = await _repository.GetAll(filter, cancellationToken);

            _logger.LogInformation("Отримано {Count} перевізників з фільтром {@Filter}", carriersList, filter);

            return carriersList.ToResponseList(MapToResponce);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні перевізників з фільтром {@Filter}", filter);
            throw;
        }
    }

    public async Task<CarrierResponce?> GetCarrierById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var carrier = await _repository.GetById(id, cancellationToken);
            if (carrier == null)
            {
                _logger.LogWarning("Перевізник з id {CarrierId} не знайдений", id);
                return null;
            }

            _logger.LogInformation("Отримано перевізника id {CarrierId}", id);
            return MapToResponce(carrier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні перевізника id {CarrierId}", id);
            throw;
        }
    }

    public async Task<CarrierResponce> AddCarrier(CarrierRequest request, CancellationToken cancellationToken)
    {
        try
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
                CreatedAt = TimeHelper.NowKyiv()
            };

            _repository.Add(carrier);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Додано нового перевізника id {CarrierId}", carrier.Id);

            return MapToResponce(carrier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при додаванні перевізника {@Request}", request);
            throw;
        }
    }

    public async Task<CarrierResponce?> UpdateCarrier(int id, CarrierRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var carrier = await _repository.GetById(id, cancellationToken);
            if (carrier == null)
            {
                _logger.LogWarning("Спроба оновити неіснуючого перевізника id {CarrierId}", id);
                return null;
            }

            carrier.Name = request.Name;
            carrier.PhoneNumber = request.PhoneNumber;
            carrier.Telegram = request.Telegram;
            carrier.VehicleType = request.VehicleType;
            carrier.MaxLoadKg = request.MaxLoadKg;
            carrier.IsActive = request.IsActive;
            carrier.FilesBase64 = request.FilesBase64;
            carrier.Regions = request.Regions;
            carrier.UpdatedAt = TimeHelper.NowKyiv();

            try
            {
                _repository.Update(carrier);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Оновлено перевізника id {CarrierId}", id);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Конфлікт одночасного оновлення перевізника id {CarrierId}: {Message}", id, ex.Message);
                throw;
            }

            return MapToResponce(carrier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні перевізника id {CarrierId} {@Request}", id, request);
            throw;
        }
    }

    public async Task<CarrierResponce?> UpdateActivity(int id, bool isActive, CancellationToken cancellationToken)
    {
        try
        {
            var carrier = await _repository.GetById(id, cancellationToken);
            if (carrier == null)
            {
                _logger.LogWarning("Спроба змінити активність неіснуючого перевізника id {CarrierId}", id);
                return null;
            }

            carrier.IsActive = isActive;
            carrier.UpdatedAt = TimeHelper.NowKyiv();

            _repository.Update(carrier);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Оновлено активність перевізника id {CarrierId} - IsActive: {IsActive}", id, isActive);

            return MapToResponce(carrier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні активності перевізника id {CarrierId}", id);
            throw;
        }
    }

    public async Task<CarrierResponce?> RemoveCarrier(int id, CancellationToken cancellationToken)
    {
        try
        {
            var carrier = await _repository.GetById(id, cancellationToken);
            if (carrier == null)
            {
                _logger.LogWarning("Спроба видалити неіснуючого перевізника id {CarrierId}", id);
                return null;
            }

            _repository.Delete(carrier);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Видалено перевізника id {CarrierId}", id);
            return MapToResponce(carrier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при видаленні перевізника id {CarrierId}", id);
            throw;
        }
    }

    private CarrierResponce MapToResponce(Carrier carrier)
    {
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
}
