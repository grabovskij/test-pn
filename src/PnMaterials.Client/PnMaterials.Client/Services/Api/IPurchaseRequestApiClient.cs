using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Services.Api;

public interface IPurchaseRequestApiClient
{
    Task<Result<IReadOnlyList<PurchaseRequestDto>>> GetAllAsync();
    Task<Result<PurchaseRequestDto>> GetByNumberAsync(string number);
    Task<Result<PurchaseRequestDto>> CreateAsync(CreatePurchaseRequestDto dto);
    Task<Result<PurchaseRequestDto>> UpdateAsync(string number, UpdatePurchaseRequestDto dto);
    Task<Result<PurchaseRequestDto>> ChangeStatusAsync(string number, ChangeStatusDto dto);
    Task<Result<IReadOnlyList<PurchaseRequestReportRowDto>>> GetReportAsync(PurchaseRequestFilterDto filter);
}
