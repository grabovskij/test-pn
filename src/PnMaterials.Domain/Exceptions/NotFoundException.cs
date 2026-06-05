namespace PnMaterials.Domain.Exceptions;

/// <summary>
/// Доменное исключение: сущность не найдена в хранилище.
/// Маппится на <c>not_found</c> / HTTP 404 в слое WebApi.
/// </summary>
public sealed class NotFoundException : Exception
{
    public string EntityName { get; }

    public NotFoundException(string entityName, object key)
        : base($"{entityName} с ключом «{key}» не найден(а)")
    {
        EntityName = entityName;
    }
}
