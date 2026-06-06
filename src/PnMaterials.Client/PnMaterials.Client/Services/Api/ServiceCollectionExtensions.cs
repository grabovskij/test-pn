using Microsoft.Extensions.DependencyInjection;

namespace PnMaterials.Client.Services.Api;

/// <summary>
/// Регистрация API-клиентов в DI-контейнере.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiClients(this IServiceCollection services, ApiClientOptions options)
    {
        var baseAddress = new Uri(options.BaseAddress);

        services.AddHttpClient<IMaterialGroupApiClient, MaterialGroupApiClient>(
            http => http.BaseAddress = baseAddress);

        services.AddHttpClient<IMaterialApiClient, MaterialApiClient>(
            http => http.BaseAddress = baseAddress);

        services.AddHttpClient<IPurchaseRequestApiClient, PurchaseRequestApiClient>(
            http => http.BaseAddress = baseAddress);

        return services;
    }
}
