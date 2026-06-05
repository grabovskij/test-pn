namespace PnMaterials.Contracts;

/// <summary>
/// Модель ошибки, единая для всех ответов сервера.
/// </summary>
public sealed class ApiError
{
    /// <summary>Машиночитаемый код ошибки (см. <see cref="ErrorCodes"/>).</summary>
    public required string Code { get; init; }

    /// <summary>Человекочитаемое сообщение на русском.</summary>
    public required string Message { get; init; }

    /// <summary>Детализация по полям (заполняется для <see cref="ErrorCodes.ValidationError"/>, иначе null).</summary>
    public IReadOnlyList<ValidationFailure>? ValidationErrors { get; init; }
}
