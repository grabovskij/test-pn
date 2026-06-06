using Microsoft.EntityFrameworkCore;
using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Repositories;
using PnMaterials.Infrastructure.Data;

namespace PnMaterials.Infrastructure.Repositories;

public sealed class EfMaterialGroupRepository : IMaterialGroupRepository
{
    private readonly PnMaterialsDbContext _context;

    public EfMaterialGroupRepository(PnMaterialsDbContext context)
    {
        _context = context;
    }

    public async Task<MaterialGroup?> GetByIdAsync(Guid id)
        => await _context.MaterialGroups.FindAsync(id);

    public async Task<IReadOnlyList<MaterialGroup>> GetAllAsync()
        => await _context.MaterialGroups.ToListAsync();

    public async Task AddAsync(MaterialGroup group)
    {
        _context.MaterialGroups.Add(group);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(MaterialGroup group)
    {
        _context.MaterialGroups.Update(group);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var group = await _context.MaterialGroups.FindAsync(id);
        if (group is not null)
        {
            _context.MaterialGroups.Remove(group);
            await _context.SaveChangesAsync();
        }
    }
}
