using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Services.Api;

public sealed class MaterialApiClient : ApiClientBase, IMaterialApiClient
{
    private const string BasePath = "api/materials";

    public MaterialApiClient(HttpClient http) : base(http) { }

    public Task<Result<IReadOnlyList<MaterialDto>>> GetAllAsync()
        => GetAsync<IReadOnlyList<MaterialDto>>(BasePath);

    public Task<Result<MaterialDto>> GetByCodeAsync(string code)
        => GetAsync<MaterialDto>($"{BasePath}/{code}");

    public Task<Result<MaterialDto>> CreateAsync(CreateMaterialDto dto)
        => PostAsync<MaterialDto>(BasePath, dto);

    public Task<Result<MaterialDto>> UpdateAsync(string code, UpdateMaterialDto dto)
        => PutAsync<MaterialDto>($"{BasePath}/{code}", dto);

    public Task<Result<object?>> DeleteAsync(string code)
        => DeleteAsync<object?>($"{BasePath}/{code}");
}
