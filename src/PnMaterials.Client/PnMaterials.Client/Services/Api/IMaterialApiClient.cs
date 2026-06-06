using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Services.Api;

public interface IMaterialApiClient
{
    Task<Result<IReadOnlyList<MaterialDto>>> GetAllAsync();
    Task<Result<MaterialDto>> GetByCodeAsync(string code);
    Task<Result<MaterialDto>> CreateAsync(CreateMaterialDto dto);
    Task<Result<MaterialDto>> UpdateAsync(string code, UpdateMaterialDto dto);
    Task<Result<object?>> DeleteAsync(string code);
}
