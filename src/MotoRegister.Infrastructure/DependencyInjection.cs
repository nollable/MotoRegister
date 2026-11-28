using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MotoRegister.Application.Interfaces;
using MotoRegister.Infrastructure.Persistence;
using MotoRegister.Infrastructure.Persistence.Repositories;
using MotoRegister.Application.Interfaces;
using MotoRegister.Infrastructure.Persistence.Repositories;

namespace MotoRegister.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<MotoRegisterDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IManufacturerRepository, ManufacturerRepository>();
        services.AddScoped<IModelRepository, ModelRepository>();

        return services;
    }
}