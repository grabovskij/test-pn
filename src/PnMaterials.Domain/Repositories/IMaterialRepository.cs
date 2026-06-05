using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Enums;

namespace PnMaterials.Domain.Repositories;

public interface IMaterialRepository
{
    Task<Material?> GetByCodeAsync(string code);
    Task<IReadOnlyList<Material>> GetAllAsync();

    /// <summary>
    /// Создаёт материал с автоматически сгенерированным кодом (через <see cref="Services.IMaterialCodeGenerator"/>).
    /// </summary>
    Task<Material> AddAsync(string name, string? description, UnitOfMeasure unit, Guid groupId);

    Task UpdateAsync(Material material);
    Task DeleteAsync(string code);
}
