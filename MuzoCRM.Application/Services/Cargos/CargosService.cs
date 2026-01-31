using Microsoft.Extensions.Logging;
using MuzoCRM.Domain.Interfaces;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.Telegram.Interfaces;
using MuzoCRM.WebApi;
using PowerUp.Domain.Responses;

namespace MuzoCRM.Application.Services.Cargos;

public class CargosService
{
    private readonly ICargoRepository _cargoRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITelegramService _telegram;
    private readonly ILogger<CargosService> _logger;

    public CargosService(
        ICargoRepository cargoRepository, 
        IUnitOfWork unitOfWork, 
        ITelegramService telegram, 
        ILogger<CargosService> logger)
    {
        _cargoRepository = cargoRepository;
        _unitOfWork = unitOfWork;
        _telegram = telegram;
        _logger = logger;
    }

    public async Task<ResponseList<CargoResponce>> GetCargos(CargoFilter filter, CancellationToken cancellationToken)
    {
        try
        {
            filter.Limit = filter.Limit == 0 ? 8 : filter.Limit;
            filter.Offset = filter.Offset < 0 ? 0 : filter.Offset;

            var cargosPage = await _cargoRepository.GetAll(filter, cancellationToken);

            _logger.LogInformation("Отримано {Count} вантажів з фільтром {@Filter}", cargosPage, filter);

            return cargosPage.ToResponseList(MapToCargoResponse);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні вантажів з фільтром {@Filter}", filter);
            throw;
        }
    }

    public async Task<CargoResponce?> GetCargoById(int id, CancellationToken cancellationToken)
    {
        try
        {
            var cargo = await _cargoRepository.GetById(id, cancellationToken);
            if (cargo == null)
            {
                _logger.LogWarning("Вантаж з id {CargoId} не знайдено", id);
                return null;
            }

            _logger.LogInformation("Отримано вантаж id {CargoId}", id);
            return MapToCargoResponse(cargo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при отриманні вантажу id {CargoId}", id);
            throw;
        }
    }

    public async Task<CargoResponce> AddCargo(CargoRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var cargo = new Cargo
            {
                Description = request.Description ?? string.Empty,
                WeightKg = request.WeightKg,
                Dimensions = request.Dimensions ?? string.Empty,
                ClientId = request.ClientId,
                FromLocation = request.FromLocation ?? string.Empty,
                ToLocation = request.ToLocation ?? string.Empty,
                AvailableFrom = request.AvailableFrom,
                AvailableTo = request.AvailableTo,
                DirectionForward = request.DirectionForward,
                Price = request.Price,
                Currency = request.Currency,
                Notes = request.Notes,
                IsActive = request.IsActive,
                CreatedAt = TimeHelper.NowKyiv()
            };

            _cargoRepository.Add(cargo);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Додано новий вантаж id {CargoId}", cargo.Id);

            var messageId = await _telegram.PublishCargoAsync(cargo);
            if (messageId.HasValue)
            {
                cargo.TelegramMessageId = (int)messageId.Value;
                _cargoRepository.Update(cargo);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                _logger.LogInformation("Вантаж id {CargoId} опубліковано в Telegram messageId {MessageId}", cargo.Id, messageId.Value);
            }

            return MapToCargoResponse(cargo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при додаванні вантажу {@Request}", request);
            throw;
        }
    }

    public async Task<CargoResponce?> UpdateCargo(int id, CargoRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var cargo = await _cargoRepository.GetById(id, cancellationToken);
            if (cargo == null)
            {
                _logger.LogWarning("Спроба оновити неіснуючий вантаж id {CargoId}", id);
                return null;
            }

            cargo.Description = request.Description ?? cargo.Description;
            cargo.WeightKg = request.WeightKg;
            cargo.Dimensions = request.Dimensions ?? cargo.Dimensions;
            cargo.ClientId = request.ClientId != 0 ? request.ClientId : cargo.ClientId;
            cargo.FromLocation = request.FromLocation ?? cargo.FromLocation;
            cargo.ToLocation = request.ToLocation ?? cargo.ToLocation;
            cargo.AvailableFrom = request.AvailableFrom;
            cargo.AvailableTo = request.AvailableTo;
            cargo.DirectionForward = request.DirectionForward;
            cargo.Price = request.Price;
            cargo.Currency = request.Currency;
            cargo.Notes = request.Notes;
            cargo.IsActive = request.IsActive;
            cargo.UpdatedAt = TimeHelper.NowKyiv();

            _cargoRepository.Update(cargo);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Оновлено вантаж id {CargoId}", id);

            if (cargo.TelegramMessageId.HasValue)
                await _telegram.UpdateCargoAsync(cargo);
            else
            {
                var messageId = await _telegram.PublishCargoAsync(cargo);
                if (messageId.HasValue)
                {
                    cargo.TelegramMessageId = (int)messageId.Value;
                    _cargoRepository.Update(cargo);
                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    _logger.LogInformation("Вантаж id {CargoId} опубліковано в Telegram messageId {MessageId}", cargo.Id, messageId.Value);
                }
            }

            return MapToCargoResponse(cargo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні вантажу id {CargoId} {@Request}", id, request);
            throw;
        }
    }

    public async Task<CargoResponce?> RemoveCargo(int id, CancellationToken cancellationToken)
    {
        try
        {
            var cargo = await _cargoRepository.GetById(id, cancellationToken);
            if (cargo == null)
            {
                _logger.LogWarning("Спроба видалити неіснуючий вантаж id {CargoId}", id);
                return null;
            }

            if (cargo.TelegramMessageId.HasValue)
                await _telegram.DeleteCargoAsync(cargo);

            _cargoRepository.Delete(cargo);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Видалено вантаж id {CargoId}", id);
            return MapToCargoResponse(cargo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при видаленні вантажу id {CargoId}", id);
            throw;
        }
    }

    public async Task<CargoResponce?> UpdateActivity(int id, bool isActive, CancellationToken cancellationToken)
    {
        try
        {
            var cargo = await _cargoRepository.GetById(id, cancellationToken);
            if (cargo == null)
            {
                _logger.LogWarning("Спроба змінити активність неіснуючого вантажу id {CargoId}", id);
                return null;
            }

            cargo.IsActive = isActive;
            cargo.UpdatedAt = TimeHelper.NowKyiv();

            _cargoRepository.Update(cargo);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (cargo.TelegramMessageId.HasValue)
                await _telegram.UpdateCargoAsync(cargo);

            _logger.LogInformation("Оновлено активність вантажу id {CargoId} - IsActive: {IsActive}", id, isActive);

            return MapToCargoResponse(cargo);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Помилка при оновленні активності вантажу id {CargoId}", id);
            throw;
        }
    }

    private CargoResponce MapToCargoResponse(Cargo cargo)
    {
        return new CargoResponce
        {
            Id = cargo.Id,
            Description = cargo.Description,
            WeightKg = cargo.WeightKg,
            Dimensions = cargo.Dimensions,
            ClientName = cargo.Client?.Name ?? "-",
            ClientPhone = cargo.Client?.Phone ?? "-",
            FromLocation = cargo.FromLocation,
            ToLocation = cargo.ToLocation,
            AvailableFrom = cargo.AvailableFrom,
            AvailableTo = cargo.AvailableTo,
            DirectionForward = cargo.DirectionForward,
            Price = cargo.Price,
            Currency = cargo.Currency,
            Notes = cargo.Notes,
            IsActive = cargo.IsActive
        };
    }
}
