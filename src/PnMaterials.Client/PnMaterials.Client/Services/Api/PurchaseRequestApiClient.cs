using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Services.Api;

public sealed class PurchaseRequestApiClient : ApiClientBase, IPurchaseRequestApiClient
{
    private const string BasePath = "api/purchase-requests";

    public PurchaseRequestApiClient(HttpClient http) : base(http) { }

    public Task<Result<IReadOnlyList<PurchaseRequestDto>>> GetAllAsync()
        => GetAsync<IReadOnlyList<PurchaseRequestDto>>(BasePath);

    public Task<Result<PurchaseRequestDto>> GetByNumberAsync(string number)
        => GetAsync<PurchaseRequestDto>($"{BasePath}/{number}");

    public Task<Result<PurchaseRequestDto>> CreateAsync(CreatePurchaseRequestDto dto)
        => PostAsync<PurchaseRequestDto>(BasePath, dto);

    public Task<Result<PurchaseRequestDto>> UpdateAsync(string number, UpdatePurchaseRequestDto dto)
        => PutAsync<PurchaseRequestDto>($"{BasePath}/{number}", dto);

    public Task<Result<PurchaseRequestDto>> ChangeStatusAsync(string number, ChangeStatusDto dto)
        => PostAsync<PurchaseRequestDto>($"{BasePath}/{number}/status", dto);

    public Task<Result<IReadOnlyList<PurchaseRequestReportRowDto>>> GetReportAsync(PurchaseRequestFilterDto filter)
        => PostAsync<IReadOnlyList<PurchaseRequestReportRowDto>>($"{BasePath}/report", filter);
}
