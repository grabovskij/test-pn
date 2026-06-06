using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Services.Api;

public interface IMaterialGroupApiClient
{
    Task<Result<IReadOnlyList<MaterialGroupDto>>> GetAllAsync();
    Task<Result<MaterialGroupDto>> GetByIdAsync(Guid id);
    Task<Result<MaterialGroupDto>> CreateAsync(CreateMaterialGroupDto dto);
    Task<Result<MaterialGroupDto>> UpdateAsync(Guid id, UpdateMaterialGroupDto dto);
    Task<Result<object?>> DeleteAsync(Guid id);
}
