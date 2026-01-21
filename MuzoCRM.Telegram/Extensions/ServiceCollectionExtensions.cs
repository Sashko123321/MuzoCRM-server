using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MuzoCRM.Telegram.Interfaces;
using MuzoCRM.Telegram.Options;
using MuzoCRM.Telegram.Services;

namespace MuzoCRM.Telegram.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMuzoTelegram(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<TelegramOptions>(
            configuration.GetSection("Telegram"));

        services.AddScoped<ITelegramService, TelegramService>();

        return services;
    }
}