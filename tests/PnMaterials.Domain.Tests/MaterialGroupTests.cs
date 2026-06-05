using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Exceptions;

namespace PnMaterials.Domain.Tests;

public class MaterialGroupTests
{
    [Fact]
    public void Constructor_ValidData_CreatesSuccessfully()
    {
        var group = new MaterialGroup(Guid.NewGuid(), "Крепёж", "Болты, гайки, шайбы");

        Assert.Equal("Крепёж", group.Name);
        Assert.Equal("Болты, гайки, шайбы", group.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyName_Throws(string? name)
    {
        var ex = Assert.Throws<DomainValidationException>(
            () => new MaterialGroup(Guid.NewGuid(), name!, "Описание"));

        Assert.Equal("name", ex.Field);
    }

    [Fact]
    public void Constructor_NameExceeds40_Throws()
    {
        var longName = new string('А', 41);

        var ex = Assert.Throws<DomainValidationException>(
            () => new MaterialGroup(Guid.NewGuid(), longName, "Описание"));

        Assert.Equal("name", ex.Field);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyDescription_Throws(string? description)
    {
        var ex = Assert.Throws<DomainValidationException>(
            () => new MaterialGroup(Guid.NewGuid(), "Крепёж", description!));

        Assert.Equal("description", ex.Field);
    }

    [Fact]
    public void Constructor_DescriptionExceeds200_Throws()
    {
        var longDesc = new string('А', 201);

        var ex = Assert.Throws<DomainValidationException>(
            () => new MaterialGroup(Guid.NewGuid(), "Крепёж", longDesc));

        Assert.Equal("description", ex.Field);
    }

    [Fact]
    public void Constructor_Name40Chars_Ok()
    {
        var name = new string('А', 40);
        var group = new MaterialGroup(Guid.NewGuid(), name, "Описание");
        Assert.Equal(40, group.Name.Length);
    }

    [Fact]
    public void Constructor_Description200Chars_Ok()
    {
        var desc = new string('А', 200);
        var group = new MaterialGroup(Guid.NewGuid(), "Крепёж", desc);
        Assert.Equal(200, group.Description.Length);
    }
}
