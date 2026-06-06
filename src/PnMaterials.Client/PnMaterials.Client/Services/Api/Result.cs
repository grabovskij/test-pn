using PnMaterials.Contracts;

namespace PnMaterials.Client.Services.Api;

/// <summary>
/// Унифицированный результат вызова API для ViewModel:
/// содержит либо значение <typeparamref name="T"/>, либо <see cref="ApiError"/>.
/// </summary>
public sealed class Result<T>
{
    private readonly T? _value;
    private readonly ApiError? _error;

    private Result(T value)
    {
        IsSuccess = true;
        _value = value;
        _error = null;
    }

    private Result(ApiError error)
    {
        IsSuccess = false;
        _value = default;
        _error = error;
    }

    public bool IsSuccess { get; }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("Нельзя получить значение из результата с ошибкой.");

    public ApiError Error => !IsSuccess
        ? _error!
        : throw new InvalidOperationException("Нельзя получить ошибку из успешного результата.");

    public static Result<T> Success(T value) => new(value);
    public static Result<T> Failure(ApiError error) => new(error);
}
