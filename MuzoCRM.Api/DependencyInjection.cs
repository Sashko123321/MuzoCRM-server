using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MuzoCRM.Application.Services.Auth;
using MuzoCRM.Application.Services.Auth.Jwt;
using MuzoCRM.Application.Services.Cargos;
using MuzoCRM.Application.Services.Carriers;
using MuzoCRM.Application.Services.Clients;
using MuzoCRM.Application.Services.Orders;
using MuzoCRM.Application.Services.Payments;
using MuzoCRM.Application.Services.Statistics;
using MuzoCRM.Application.Services.Users;
using MuzoCRM.Domain.Interfaces;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Infrastructure;
using MuzoCRM.Infrastructure.Repositories;
using MuzoCRM.Telegram.Interfaces;
using MuzoCRM.Telegram.Options;
using MuzoCRM.Telegram.Services;

namespace MuzoCRM.WebApi;

public static class DependencyInjection
{
    public static IServiceCollection AddMuzoCrmApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMemoryCache();

        services.AddDbContext<DataContext>(options => options.UseSqlServer(configuration.GetConnectionString("Local"))); ;

        services.AddScoped<IUnitOfWork>(s => s.GetRequiredService<DataContext>());

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<ICargoRepository, CargoRepository>();
        services.AddScoped<ICarrierRepository, CarrierRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IClientRepository, ClientRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        services.AddTransient<IJwtGenerator, JwtGenerator>();
        services.AddScoped<AuthService>();
        services.AddScoped<CarriersService>();
        services.AddScoped<CargosService>();
        services.AddScoped<ClientsService>();
        services.AddScoped<PaymentsService>();
        services.AddScoped<UsersService>();
        services.AddScoped<StatisticsService>();
        services.AddScoped<OrderService>();
        services.AddScoped<ITelegramService, TelegramService>();
        
        services.Configure<TelegramOptions>(
            configuration.GetSection("Telegram"));
        services.AddScoped<ITelegramService, TelegramService>();

        return services;
    }

    public static IServiceCollection AddAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtSettings = configuration.GetSection("Jwt").Get<JwtSettings>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
                };
            });

        return services;
    }
}
