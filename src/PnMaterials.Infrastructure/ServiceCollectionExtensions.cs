using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PnMaterials.Domain.Repositories;
using PnMaterials.Infrastructure.Data;
using PnMaterials.Infrastructure.Repositories;

namespace PnMaterials.Infrastructure;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Регистрирует EF Core реализации репозиториев и <see cref="PnMaterialsDbContext"/>.
    /// Заменяет in-memory реализации — вызывающий код (WebApi/Client) не требует изменений.
    /// </summary>
    public static IServiceCollection AddEfCoreInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<PnMaterialsDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IMaterialGroupRepository, EfMaterialGroupRepository>();
        services.AddScoped<IMaterialRepository, EfMaterialRepository>();
        services.AddScoped<IPurchaseRequestRepository, EfPurchaseRequestRepository>();

        return services;
    }
}
