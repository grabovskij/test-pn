using System.Collections.Concurrent;
using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Repositories;

namespace PnMaterials.Infrastructure.Repositories;

public sealed class InMemoryMaterialGroupRepository : IMaterialGroupRepository
{
    private readonly ConcurrentDictionary<Guid, MaterialGroup> _store = new();

    public Task<MaterialGroup?> GetByIdAsync(Guid id)
    {
        _store.TryGetValue(id, out var group);
        return Task.FromResult(group);
    }

    public Task<IReadOnlyList<MaterialGroup>> GetAllAsync()
    {
        IReadOnlyList<MaterialGroup> result = _store.Values.ToList();
        return Task.FromResult(result);
    }

    public Task AddAsync(MaterialGroup group)
    {
        if (!_store.TryAdd(group.Id, group))
            throw new InvalidOperationException($"Группа с Id {group.Id} уже существует");

        return Task.CompletedTask;
    }

    public Task UpdateAsync(MaterialGroup group)
    {
        if (!_store.ContainsKey(group.Id))
            throw new KeyNotFoundException($"Группа с Id {group.Id} не найдена");

        _store[group.Id] = group;
        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id)
    {
        _store.TryRemove(id, out _);
        return Task.CompletedTask;
    }
}
