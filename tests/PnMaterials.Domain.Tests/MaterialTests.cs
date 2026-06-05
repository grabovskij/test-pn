using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Enums;
using PnMaterials.Domain.Exceptions;

namespace PnMaterials.Domain.Tests;

public class MaterialTests
{
    private static Material CreateValid(
        string code = "10000001",
        string name = "Болт М8",
        string? description = "Болт с шестигранной головкой",
        UnitOfMeasure unit = UnitOfMeasure.Piece,
        Guid? groupId = null)
    {
        return new Material(code, name, description, unit, groupId ?? Guid.NewGuid());
    }

    [Fact]
    public void Constructor_ValidData_CreatesSuccessfully()
    {
        var material = CreateValid();

        Assert.Equal("10000001", material.Code);
        Assert.Equal("Болт М8", material.Name);
        Assert.Equal("Болт с шестигранной головкой", material.Description);
        Assert.Equal(UnitOfMeasure.Piece, material.Unit);
    }

    [Fact]
    public void Constructor_NameExceeds40_Throws()
    {
        var longName = new string('А', 41);

        var ex = Assert.Throws<DomainValidationException>(
            () => CreateValid(name: longName));

        Assert.Equal("name", ex.Field);
    }

    [Fact]
    public void Constructor_DescriptionExceeds200_Throws()
    {
        var longDesc = new string('А', 201);

        var ex = Assert.Throws<DomainValidationException>(
            () => CreateValid(description: longDesc));

        Assert.Equal("description", ex.Field);
    }

    [Fact]
    public void Constructor_NullDescription_Allowed()
    {
        // Description опционально — null допускается
        var material = CreateValid(description: null);
        Assert.Null(material.Description);
    }

    [Fact]
    public void Constructor_EmptyStringDescription_Allowed()
    {
        // Пустая строка тоже допустима для опционального поля
        var material = CreateValid(description: "");
        Assert.Equal("", material.Description);
    }
}
