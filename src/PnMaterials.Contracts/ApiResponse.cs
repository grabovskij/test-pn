namespace PnMaterials.Contracts;

/// <summary>
/// Единый конверт ответа сервера.
/// Для коллекций используется <c>ApiResponse&lt;IReadOnlyList&lt;T&gt;&gt;</c> —
/// отдельный тип-обёртка для пагинации в рамках вертикального среза не вводится.
/// </summary>
public sealed class ApiResponse<T>
{
    public bool Success { get; init; }
    public T? Data { get; init; }
    public ApiError? Error { get; init; }

    /// <summary>Создаёт успешный ответ с полезной нагрузкой.</summary>
    public static ApiResponse<T> Ok(T data) => new()
    {
        Success = true,
        Data = data,
        Error = null
    };

    /// <summary>Создаёт ответ с ошибкой.</summary>
    public static ApiResponse<T> Fail(ApiError error) => new()
    {
        Success = false,
        Data = default,
        Error = error
    };
}
