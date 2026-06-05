namespace PnMaterials.Contracts.Dto;

// --- Чтение ---

/// <remarks>
/// Единица измерения (<see cref="Unit"/>) передаётся строковым именем enum
/// (например, "Kilogram", "Meter"). Выбор зафиксирован: строковое имя enum,
/// единообразно для всех перечислений в DTO.
/// </remarks>
public sealed class MaterialDto
{
    public required string Code { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required string Unit { get; init; }
    public required Guid GroupId { get; init; }
}

// --- Команды ---

/// <summary>
/// Команда создания материала. Код не передаётся — присваивается системой.
/// </summary>
public sealed class CreateMaterialDto
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required string Unit { get; init; }
    public required Guid GroupId { get; init; }
}

public sealed class UpdateMaterialDto
{
    public required string Name { get; init; }
    public string? Description { get; init; }
    public required string Unit { get; init; }
    public required Guid GroupId { get; init; }
}
