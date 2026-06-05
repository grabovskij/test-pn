namespace PnMaterials.Contracts.Dto;

// --- Чтение ---

public sealed class MaterialGroupDto
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
}

// --- Команды ---

public sealed class CreateMaterialGroupDto
{
    public required string Name { get; init; }
    public required string Description { get; init; }
}

public sealed class UpdateMaterialGroupDto
{
    public required string Name { get; init; }
    public required string Description { get; init; }
}
