using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Domain.Models;
using MuzoCRM.Domain.Models.Filters;
using MuzoCRM.Telegram.Interfaces;
using MuzoCRM.WebApi.Requests;
using MuzoCRM.WebApi.Responces;
using MuzoCRM.WebApi.Responces.Base;

namespace MuzoCRM.WebApi.Services;

public class CargoService
{
    private readonly ICargoRepository _repository;
    private readonly ILogger<CargoService> _logger;
    private readonly ITelegramService _telegram;

    public CargoService(ICargoRepository repository, ILogger<CargoService> logger, ITelegramService telegram)
    {
        _repository = repository;
        _logger = logger;
        _telegram = telegram; 
    }

    public async Task<PagedResponse<CargoResponce>> GetCargos(CargoFilter filter)
    {
        filter.Limit = filter.Limit == 0 ? 8 : filter.Limit;
        filter.Offset = filter.Offset < 0 ? 0 : filter.Offset;

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        var cargosPage = await _repository.GetCargos(filter);

        var filterForCount = new CargoFilter
        {
            SearchField = filter.SearchField,
            IsActive = filter.IsActive,
            Limit = 0,
            Offset = 0
        };
        var allCargosFiltered = await _repository.GetCargos(filterForCount);
        var totalCount = allCargosFiltered.Length;

        stopwatch.Stop();

        return new PagedResponse<CargoResponce>
        {
            Data = cargosPage
                .Select(c => new CargoResponce
                {
                    Id = c.Id,
                    Description = c.Description,
                    WeightKg = c.WeightKg,
                    Dimensions = c.Dimensions,
                    ClientName = c.Client?.Name ?? "-",
                    ClientPhone = c.Client?.Phone ?? "-",
                    FromLocation = c.FromLocation,
                    ToLocation = c.ToLocation,
                    AvailableFrom = c.AvailableFrom,
                    AvailableTo = c.AvailableTo,
                    DirectionForward = c.DirectionForward,
                    Price = c.Price,
                    Currency = c.Currency,
                    Notes = c.Notes,
                    IsActive = c.IsActive
                })
                .ToList(),
            Page = (filter.Offset / filter.Limit) + 1,
            PageSize = cargosPage.Length,
            TotalCount = totalCount,
            ElapsedMilliseconds = stopwatch.ElapsedMilliseconds
        };
    }

    public async Task<CargoResponce?> GetCargoById(int id)
    {
        var cargo = await _repository.Get(id);
        if (cargo == null) return null;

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

public async Task<CargoResponce> AddCargo(CargoRequest request)
{
    // Створюємо новий вантаж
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
        CreatedAt = TimeHelper.NowKyiv(),
    };

    // Додаємо через репозиторій
    var created = await _repository.Add(cargo);

    // 🔹 Публікація в Telegram
    var messageId = await _telegram.PublishCargoAsync(created);
    if (messageId.HasValue)
    {
        created.TelegramMessageId = (int)messageId.Value;
        // Оновлюємо через репозиторій
        await _repository.Update(created);
    }

    // Підвантажуємо Client, щоб точно мати ім'я та телефон
    if (created.Client == null && created.ClientId != 0)
    {
        created = await _repository.Get(created.Id); // репозиторій має робити Include(c => c.Client)
    }

    // Повертаємо DTO
    return new CargoResponce
    {
        Id = created.Id,
        Description = created.Description,
        WeightKg = created.WeightKg,
        Dimensions = created.Dimensions,
        ClientName = created.Client?.Name ?? "-",
        ClientPhone = created.Client?.Phone ?? "-",
        FromLocation = created.FromLocation,
        ToLocation = created.ToLocation,
        AvailableFrom = created.AvailableFrom,
        AvailableTo = created.AvailableTo,
        DirectionForward = created.DirectionForward,
        Price = created.Price,
        Currency = created.Currency,
        Notes = created.Notes,
        IsActive = created.IsActive
    };
}


   public async Task<CargoResponce?> UpdateCargo(int id, CargoRequest request)
{
    // Отримуємо вантаж через репозиторій
    var cargo = await _repository.Get(id);
    if (cargo == null) return null;

    // Оновлюємо поля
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

    Cargo? updated;

    try
    {
        // Оновлення через репозиторій, з concurrency
        updated = await _repository.Update(cargo);
        if (updated == null) return null;
    }
    catch (InvalidOperationException ex)
    {
        // Конфлікт оновлення (Concurrency)
        _logger.LogWarning("Concurrency conflict while updating Cargo {CargoId}: {Message}", id, ex.Message);
        throw new InvalidOperationException("Цей вантаж вже був змінений іншим користувачем.");
    }

    // 🔹 Telegram
    if (updated.TelegramMessageId.HasValue)
    {
        await _telegram.UpdateCargoAsync(updated);
    }
    else
    {
        var messageId = await _telegram.PublishCargoAsync(updated);
        if (messageId.HasValue)
        {
            updated.TelegramMessageId = (int)messageId.Value;
            // Знову оновлюємо через репозиторій
            await _repository.Update(updated);
        }
    }

    // Повертаємо DTO
    return new CargoResponce
    {
        Id = updated.Id,
        Description = updated.Description,
        WeightKg = updated.WeightKg,
        Dimensions = updated.Dimensions,
        ClientName = updated.Client?.Name ?? "-",  // можливо, треба додатково підвантажити Client через репозиторій
        ClientPhone = updated.Client?.Phone ?? "-",
        FromLocation = updated.FromLocation,
        ToLocation = updated.ToLocation,
        AvailableFrom = updated.AvailableFrom,
        AvailableTo = updated.AvailableTo,
        DirectionForward = updated.DirectionForward,
        Price = updated.Price,
        Currency = updated.Currency,
        Notes = updated.Notes,
        IsActive = updated.IsActive
    };
}

    public async Task<CargoResponce?> RemoveCargo(int id)
    {
        var cargo = await _repository.Get(id);
        if (cargo == null) return null;

        if (cargo.TelegramMessageId.HasValue)
            await _telegram.DeleteCargoAsync(cargo);

        var deleted = await _repository.Delete(id);
        if (deleted == null) return null;

        return new CargoResponce
        {
            Id = deleted.Id,
            Description = deleted.Description,
            WeightKg = deleted.WeightKg,
            Dimensions = deleted.Dimensions,
            ClientName = deleted.Client?.Name ?? "-",
            ClientPhone = deleted.Client?.Phone ?? "-",
            FromLocation = deleted.FromLocation,
            ToLocation = deleted.ToLocation,
            AvailableFrom = deleted.AvailableFrom,
            AvailableTo = deleted.AvailableTo,
            DirectionForward = deleted.DirectionForward,
            Price = deleted.Price,
            Currency = deleted.Currency,
            Notes = deleted.Notes,
            IsActive = deleted.IsActive
        };
    }

    public async Task<CargoResponce?> UpdateActivity(int id, bool isActive)
    {
        var cargo = await _repository.Get(id);
        if (cargo == null) return null;

        cargo.IsActive = isActive;
        cargo.UpdatedAt = TimeHelper.NowKyiv();

        var updated = await _repository.Update(cargo);
        if (updated == null) return null;

        if (updated.TelegramMessageId.HasValue)
            await _telegram.UpdateCargoAsync(updated);

        return new CargoResponce
        {
            Id = updated.Id,
            Description = updated.Description,
            WeightKg = updated.WeightKg,
            Dimensions = updated.Dimensions,
            ClientName = updated.Client?.Name ?? "-",
            ClientPhone = updated.Client?.Phone ?? "-",
            FromLocation = updated.FromLocation,
            ToLocation = updated.ToLocation,
            AvailableFrom = updated.AvailableFrom,
            AvailableTo = updated.AvailableTo,
            DirectionForward = updated.DirectionForward,
            Price = updated.Price,
            Currency = updated.Currency,
            Notes = updated.Notes,
            IsActive = updated.IsActive
        };
    }
}