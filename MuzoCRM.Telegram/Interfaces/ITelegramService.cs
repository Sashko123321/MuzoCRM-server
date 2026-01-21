using MuzoCRM.Domain.Models;

namespace MuzoCRM.Telegram.Interfaces;

public interface ITelegramService
{
    Task<long?> PublishCargoAsync(Cargo cargo);
    Task UpdateCargoAsync(Cargo cargo);
    Task DeleteCargoAsync(Cargo cargo);
}