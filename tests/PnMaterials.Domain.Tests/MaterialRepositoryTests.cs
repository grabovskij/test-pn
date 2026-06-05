using PnMaterials.Domain.Enums;
using PnMaterials.Domain.Services;
using PnMaterials.Infrastructure.Repositories;

namespace PnMaterials.Domain.Tests;

public class MaterialRepositoryTests
{
    private static InMemoryMaterialRepository CreateRepo(long? lastUsedCode = null)
    {
        var generator = new SequentialMaterialCodeGenerator(lastUsedCode);
        return new InMemoryMaterialRepository(generator);
    }

    [Fact]
    public async Task Add_AssignsEightDigitCodeStartingWithOne()
    {
        var repo = CreateRepo();
        var groupId = Guid.NewGuid();

        var material = await repo.AddAsync("Труба", "Стальная", UnitOfMeasure.Meter, groupId);

        Assert.Equal(8, material.Code.Length);
        Assert.True(material.Code.All(char.IsDigit));
        Assert.Equal('1', material.Code[0]);
    }

    [Fact]
    public async Task TwoAdds_GiveDifferentAscendingCodes()
    {
        var repo = CreateRepo();
        var groupId = Guid.NewGuid();

        var m1 = await repo.AddAsync("Труба", null, UnitOfMeasure.Meter, groupId);
        var m2 = await repo.AddAsync("Кабель", null, UnitOfMeasure.Kilowatt, groupId);

        Assert.NotEqual(m1.Code, m2.Code);
        Assert.True(long.Parse(m2.Code) > long.Parse(m1.Code));
    }

    [Fact]
    public async Task Add_ThenGetByCode_ReturnsMaterial()
    {
        var repo = CreateRepo();
        var groupId = Guid.NewGuid();

        var added = await repo.AddAsync("Труба", "Стальная", UnitOfMeasure.Meter, groupId);
        var result = await repo.GetByCodeAsync(added.Code);

        Assert.NotNull(result);
        Assert.Equal(added.Code, result.Code);
        Assert.Equal("Труба", result.Name);
        Assert.Equal("Стальная", result.Description);
        Assert.Equal(UnitOfMeasure.Meter, result.Unit);
        Assert.Equal(groupId, result.GroupId);
    }

    [Fact]
    public async Task GetByCode_NonExistent_ReturnsNull()
    {
        var repo = CreateRepo();

        var result = await repo.GetByCodeAsync("10000001");

        Assert.Null(result);
    }

    [Fact]
    public async Task Update_ChangesFields()
    {
        var repo = CreateRepo();
        var groupId = Guid.NewGuid();
        var newGroupId = Guid.NewGuid();

        var material = await repo.AddAsync("Труба", "Стальная", UnitOfMeasure.Meter, groupId);
        material.Update("Кабель", "Силовой", UnitOfMeasure.Kilowatt, newGroupId);
        await repo.UpdateAsync(material);

        var result = await repo.GetByCodeAsync(material.Code);

        Assert.NotNull(result);
        Assert.Equal("Кабель", result.Name);
        Assert.Equal("Силовой", result.Description);
        Assert.Equal(UnitOfMeasure.Kilowatt, result.Unit);
        Assert.Equal(newGroupId, result.GroupId);
    }

    [Fact]
    public async Task Delete_RemovesMaterial()
    {
        var repo = CreateRepo();
        var groupId = Guid.NewGuid();

        var material = await repo.AddAsync("Труба", null, UnitOfMeasure.Meter, groupId);
        await repo.DeleteAsync(material.Code);

        var result = await repo.GetByCodeAsync(material.Code);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAll_ReturnsAllAdded()
    {
        var repo = CreateRepo();
        var groupId = Guid.NewGuid();

        await repo.AddAsync("Труба", null, UnitOfMeasure.Meter, groupId);
        await repo.AddAsync("Кабель", null, UnitOfMeasure.Kilowatt, groupId);

        var all = await repo.GetAllAsync();

        Assert.Equal(2, all.Count);
    }
}
