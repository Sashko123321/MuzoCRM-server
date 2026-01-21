using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MuzoCRM.Domain.Models;
using MuzoCRM.Telegram.Formatters;
using MuzoCRM.Telegram.Interfaces;
using MuzoCRM.Telegram.Options;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;

namespace MuzoCRM.Telegram.Services;

public class TelegramService : ITelegramService
{
    private readonly TelegramBotClient _bot;
    private readonly TelegramOptions _options;
    private readonly ILogger<TelegramService> _logger;

    public TelegramService(
        IOptions<TelegramOptions> options,
        ILogger<TelegramService> logger)
    {
        _options = options.Value;
        _bot = new TelegramBotClient(_options.BotToken);
        _logger = logger;
    }

    public async Task<long?> PublishCargoAsync(Cargo cargo)
    {
        try
        {
            var message = await _bot.SendMessage(
                chatId: _options.ChannelId,
                text: CargoTelegramFormatter.Format(cargo),
                parseMode: ParseMode.Markdown
            );

            return message.MessageId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Telegram publish failed. CargoId={CargoId}", cargo.Id);
            return null;
        }
    }

    public async Task UpdateCargoAsync(Cargo cargo)
    {
        if (!cargo.TelegramMessageId.HasValue)
            return;

        try
        {
            await _bot.EditMessageText(
                chatId: _options.ChannelId,
                messageId: (int)cargo.TelegramMessageId.Value,
                text: CargoTelegramFormatter.Format(cargo),
                parseMode: ParseMode.Markdown
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Telegram update failed. CargoId={CargoId}", cargo.Id);
        }
    }
    
    
    public async Task DeleteCargoAsync(Cargo cargo)
    {
        if (!cargo.TelegramMessageId.HasValue)
            return;

        try
        {
            await _bot.DeleteMessage(
                chatId: _options.ChannelId,
                messageId: (int)cargo.TelegramMessageId.Value
            );
            cargo.TelegramMessageId = null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Telegram delete failed. CargoId={CargoId}", cargo.Id);
        }
    }

}