using System.Collections.Concurrent;
using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Enums;
using PnMaterials.Domain.Repositories;
using PnMaterials.Domain.Services;

namespace PnMaterials.Infrastructure.Repositories;

public sealed class InMemoryMaterialRepository : IMaterialRepository
{
    private readonly ConcurrentDictionary<string, Material> _store = new();
    private readonly IMaterialCodeGenerator _codeGenerator;

    public InMemoryMaterialRepository(IMaterialCodeGenerator codeGenerator)
    {
        _codeGenerator = codeGenerator;
    }

    public Task<Material?> GetByCodeAsync(string code)
    {
        _store.TryGetValue(code, out var material);
        return Task.FromResult(material);
    }

    public Task<IReadOnlyList<Material>> GetAllAsync()
    {
        IReadOnlyList<Material> result = _store.Values.ToList();
        return Task.FromResult(result);
    }

    public Task<Material> AddAsync(string name, string? description, UnitOfMeasure unit, Guid groupId)
    {
        var code = _codeGenerator.GenerateNext();
        var material = new Material(code, name, description, unit, groupId);

        if (!_store.TryAdd(code, material))
            throw new InvalidOperationException($"Материал с кодом {code} уже существует");

        return Task.FromResult(material);
    }

    public Task UpdateAsync(Material material)
    {
        if (!_store.ContainsKey(material.Code))
            throw new KeyNotFoundException($"Материал с кодом {material.Code} не найден");

        _store[material.Code] = material;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(string code)
    {
        _store.TryRemove(code, out _);
        return Task.CompletedTask;
    }
}
