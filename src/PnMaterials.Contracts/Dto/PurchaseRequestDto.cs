namespace PnMaterials.Contracts.Dto;

// --- Чтение ---

/// <remarks>
/// Статус (<see cref="Status"/>) передаётся строковым именем enum
/// (например, "Created", "InProgress"). Единообразно с остальными перечислениями в DTO.
/// </remarks>
public sealed class PurchaseRequestDto
{
    public required string Number { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required DateTime DeliveryDate { get; init; }
    public required string Status { get; init; }
    public required IReadOnlyList<PurchaseRequestItemDto> Items { get; init; }
}

// --- Команды ---

/// <summary>
/// Команда создания заявки. Номер, дата создания и статус не передаются — присваиваются системой.
/// </summary>
public sealed class CreatePurchaseRequestDto
{
    public DateTime? DeliveryDate { get; init; }
    public required IReadOnlyList<CreatePurchaseRequestItemDto> Items { get; init; }
}

/// <summary>
/// Команда обновления заявки (редактируемые поля).
/// </summary>
public sealed class UpdatePurchaseRequestDto
{
    public required DateTime DeliveryDate { get; init; }
}

/// <summary>
/// Команда смены статуса заявки.
/// </summary>
public sealed class ChangeStatusDto
{
    /// <summary>Целевой статус — строковое имя enum (например, "InProgress").</summary>
    public required string Status { get; init; }
}
