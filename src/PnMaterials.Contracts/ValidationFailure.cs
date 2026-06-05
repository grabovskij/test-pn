namespace PnMaterials.Contracts;

/// <summary>
/// Ошибка валидации по конкретному полю.
/// </summary>
public sealed class ValidationFailure
{
    public required string Field { get; init; }
    public required string Message { get; init; }
}
