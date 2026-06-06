using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Services.Api;

public sealed class MaterialGroupApiClient : ApiClientBase, IMaterialGroupApiClient
{
    private const string BasePath = "api/material-groups";

    public MaterialGroupApiClient(HttpClient http) : base(http) { }

    public Task<Result<IReadOnlyList<MaterialGroupDto>>> GetAllAsync()
        => GetAsync<IReadOnlyList<MaterialGroupDto>>(BasePath);

    public Task<Result<MaterialGroupDto>> GetByIdAsync(Guid id)
        => GetAsync<MaterialGroupDto>($"{BasePath}/{id}");

    public Task<Result<MaterialGroupDto>> CreateAsync(CreateMaterialGroupDto dto)
        => PostAsync<MaterialGroupDto>(BasePath, dto);

    public Task<Result<MaterialGroupDto>> UpdateAsync(Guid id, UpdateMaterialGroupDto dto)
        => PutAsync<MaterialGroupDto>($"{BasePath}/{id}", dto);

    public Task<Result<object?>> DeleteAsync(Guid id)
        => DeleteAsync<object?>($"{BasePath}/{id}");
}
