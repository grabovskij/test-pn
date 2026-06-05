namespace PnMaterials.Contracts.Dto;

// --- Чтение ---

public sealed class PurchaseRequestItemDto
{
    public required string MaterialCode { get; init; }
    public required string MaterialName { get; init; }
    public required string Unit { get; init; }
    public required decimal Quantity { get; init; }
    public string? Note { get; init; }
}

// --- Команда создания позиции (входит в CreatePurchaseRequestDto) ---

public sealed class CreatePurchaseRequestItemDto
{
    public required string MaterialCode { get; init; }
    public required string MaterialName { get; init; }
    public required string Unit { get; init; }
    public required decimal Quantity { get; init; }
    public string? Note { get; init; }
}
