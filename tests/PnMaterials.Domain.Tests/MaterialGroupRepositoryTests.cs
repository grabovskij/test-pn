using PnMaterials.Domain.Entities;
using PnMaterials.Infrastructure.Repositories;

namespace PnMaterials.Domain.Tests;

public class MaterialGroupRepositoryTests
{
    private readonly InMemoryMaterialGroupRepository _repo = new();

    private static MaterialGroup CreateGroup(string name = "Трубы", string description = "Трубы стальные") =>
        new(Guid.NewGuid(), name, description);

    [Fact]
    public async Task Add_ThenGetById_ReturnsGroup()
    {
        var group = CreateGroup();

        await _repo.AddAsync(group);
        var result = await _repo.GetByIdAsync(group.Id);

        Assert.NotNull(result);
        Assert.Equal(group.Id, result.Id);
        Assert.Equal(group.Name, result.Name);
        Assert.Equal(group.Description, result.Description);
    }

    [Fact]
    public async Task GetById_NonExistent_ReturnsNull()
    {
        var result = await _repo.GetByIdAsync(Guid.NewGuid());

        Assert.Null(result);
    }

    [Fact]
    public async Task Update_ChangesFields()
    {
        var group = CreateGroup();
        await _repo.AddAsync(group);

        group.Update("Кабели", "Кабели силовые");
        await _repo.UpdateAsync(group);

        var result = await _repo.GetByIdAsync(group.Id);

        Assert.NotNull(result);
        Assert.Equal("Кабели", result.Name);
        Assert.Equal("Кабели силовые", result.Description);
    }

    [Fact]
    public async Task Delete_RemovesGroup()
    {
        var group = CreateGroup();
        await _repo.AddAsync(group);

        await _repo.DeleteAsync(group.Id);
        var result = await _repo.GetByIdAsync(group.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAll_ReturnsAllAdded()
    {
        var g1 = CreateGroup("Трубы", "Трубы стальные");
        var g2 = CreateGroup("Кабели", "Кабели силовые");

        await _repo.AddAsync(g1);
        await _repo.AddAsync(g2);

        var all = await _repo.GetAllAsync();

        Assert.Equal(2, all.Count);
        Assert.Contains(all, g => g.Id == g1.Id);
        Assert.Contains(all, g => g.Id == g2.Id);
    }
}
