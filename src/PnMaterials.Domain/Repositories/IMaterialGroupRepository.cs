using PnMaterials.Domain.Entities;

namespace PnMaterials.Domain.Repositories;

public interface IMaterialGroupRepository
{
    Task<MaterialGroup?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<MaterialGroup>> GetAllAsync();
    Task AddAsync(MaterialGroup group);
    Task UpdateAsync(MaterialGroup group);
    Task DeleteAsync(Guid id);
}
