namespace PnMaterials.Contracts.Dto;

public sealed class PurchaseRequestFilterDto
{
    public IReadOnlyList<string>? Numbers { get; init; }
    public IReadOnlyList<string>? MaterialCodes { get; init; }
    public string? MaterialNamePattern { get; init; }
    public DateTime? DeliveryDateFrom { get; init; }
    public DateTime? DeliveryDateTo { get; init; }
    public string? Status { get; init; }
    public bool StatusNotEqual { get; init; }
}
