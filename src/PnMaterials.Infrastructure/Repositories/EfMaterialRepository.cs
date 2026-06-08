using Microsoft.EntityFrameworkCore;
using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Enums;
using PnMaterials.Domain.Repositories;
using PnMaterials.Infrastructure.Data;

namespace PnMaterials.Infrastructure.Repositories;

public sealed class EfMaterialRepository : IMaterialRepository
{
    private readonly PnMaterialsDbContext _context;

    public EfMaterialRepository(PnMaterialsDbContext context)
    {
        _context = context;
    }

    public async Task<Material?> GetByCodeAsync(string code)
        => await _context.Materials.FindAsync(code);

    public async Task<IReadOnlyList<Material>> GetAllAsync()
        => await _context.Materials.ToListAsync();

    public async Task<Material> AddAsync(string name, string? description, UnitOfMeasure unit, Guid groupId)
    {
        var connection = _context.Database.GetDbConnection();
        await _context.Database.OpenConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT NEXT VALUE FOR MaterialCodeSequence";
        var nextValue = (long)(await command.ExecuteScalarAsync())!;

        var code = nextValue.ToString("D8");
        var material = new Material(code, name, description, unit, groupId);

        _context.Materials.Add(material);
        await _context.SaveChangesAsync();

        return material;
    }

    public async Task UpdateAsync(Material material)
    {
        _context.Materials.Update(material);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(string code)
    {
        var material = await _context.Materials.FindAsync(code);
        if (material is not null)
        {
            _context.Materials.Remove(material);
            await _context.SaveChangesAsync();
        }
    }
}
