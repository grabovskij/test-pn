namespace PnMaterials.Contracts.Dto;

public sealed class PurchaseRequestReportRowDto
{
    public required string Number { get; init; }
    public required DateTime DeliveryDate { get; init; }
    public required string Status { get; init; }
}
