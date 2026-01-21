using Microsoft.EntityFrameworkCore;
using MuzoCRM.Domain.Interfaces.Repositories;
using MuzoCRM.Storage;
using MuzoCRM.Storage.Repositories;

namespace MuzoCRM.WebApi;

public static class DependencyInjection
{
    public static IServiceCollection AddDependency(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<DataContext>(options => options.UseSqlServer("MuzoCRM"));

        services.AddScoped<ICargoRepository, CargoRepository>();
        services.AddScoped<ICarrierRepository, CarrierRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        
        return services;
    }
}