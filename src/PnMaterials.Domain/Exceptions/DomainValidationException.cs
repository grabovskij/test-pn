namespace PnMaterials.Domain.Exceptions;

/// <summary>
/// Доменное исключение при нарушении валидации (обязательность, длина, формат).
/// Маппится на <c>validation_error</c> / HTTP 400 в слое WebApi (задача 8).
/// </summary>
public sealed class DomainValidationException : Exception
{
    public string Field { get; }

    public DomainValidationException(string field, string message)
        : base(message)
    {
        Field = field;
    }
}
