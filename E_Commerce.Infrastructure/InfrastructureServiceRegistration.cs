using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        return services;
    }
}
