namespace PnMaterials.Contracts;

/// <summary>
/// Машиночитаемые коды ошибок, единые для сервера и клиента.
/// </summary>
public static class ErrorCodes
{
    /// <summary>Нарушение доменной валидации (длины, обязательность, формат).</summary>
    public const string ValidationError = "validation_error";

    /// <summary>Сущность не найдена.</summary>
    public const string NotFound = "not_found";

    /// <summary>Недопустимый переход статуса заявки.</summary>
    public const string InvalidStatusTransition = "invalid_status_transition";

    /// <summary>Конфликт состояния (прочее).</summary>
    public const string Conflict = "conflict";

    /// <summary>Необработанная ошибка сервера.</summary>
    public const string InternalError = "internal_error";
}
