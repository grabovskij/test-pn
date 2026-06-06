namespace PnMaterials.Client.Services.Api;

/// <summary>
/// Конфигурация базового адреса WebApi.
/// </summary>
public sealed class ApiClientOptions
{
    public required string BaseAddress { get; init; }
}
