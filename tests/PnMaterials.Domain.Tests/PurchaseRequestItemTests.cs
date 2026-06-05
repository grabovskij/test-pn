using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Enums;
using PnMaterials.Domain.Exceptions;

namespace PnMaterials.Domain.Tests;

public class PurchaseRequestItemTests
{
    private static PurchaseRequestItem CreateValid(
        string materialCode = "10000001",
        string materialName = "Болт М8",
        UnitOfMeasure unit = UnitOfMeasure.Piece,
        decimal quantity = 100m,
        string? note = null)
    {
        return new PurchaseRequestItem(materialCode, materialName, unit, quantity, note);
    }

    [Fact]
    public void Constructor_ValidData_CreatesSuccessfully()
    {
        var item = CreateValid();

        Assert.Equal("10000001", item.MaterialCode);
        Assert.Equal("Болт М8", item.MaterialName);
        Assert.Equal(UnitOfMeasure.Piece, item.Unit);
        Assert.Equal(100m, item.Quantity);
        Assert.Null(item.Note);
    }

    [Fact]
    public void Constructor_Quantity8Digits_Ok()
    {
        var item = CreateValid(quantity: 99_999_999m);
        Assert.Equal(99_999_999m, item.Quantity);
    }

    [Fact]
    public void Constructor_Quantity9Digits_Throws()
    {
        var ex = Assert.Throws<DomainValidationException>(
            () => CreateValid(quantity: 100_000_000m));

        Assert.Equal("quantity", ex.Field);
    }

    [Fact]
    public void Constructor_QuantityZero_Throws()
    {
        var ex = Assert.Throws<DomainValidationException>(
            () => CreateValid(quantity: 0m));

        Assert.Equal("quantity", ex.Field);
    }

    [Fact]
    public void Constructor_Note200Chars_Ok()
    {
        var note = new string('А', 200);
        var item = CreateValid(note: note);
        Assert.Equal(200, item.Note!.Length);
    }

    [Fact]
    public void Constructor_Note201Chars_Throws()
    {
        var note = new string('А', 201);

        var ex = Assert.Throws<DomainValidationException>(
            () => CreateValid(note: note));

        Assert.Equal("note", ex.Field);
    }

    [Fact]
    public void Constructor_QuantityWithFraction8IntegerDigits_Ok()
    {
        // 8 знаков целой части + дробная часть — допустимо
        var item = CreateValid(quantity: 99_999_999.99m);
        Assert.Equal(99_999_999.99m, item.Quantity);
    }
}
