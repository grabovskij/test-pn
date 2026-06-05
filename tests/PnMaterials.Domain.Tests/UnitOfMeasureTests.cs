using PnMaterials.Domain.Enums;

namespace PnMaterials.Domain.Tests;

public class UnitOfMeasureTests
{
    [Fact]
    public void UnitOfMeasure_ContainsExactly11Values()
    {
        var values = Enum.GetValues<UnitOfMeasure>();
        Assert.Equal(11, values.Length);
    }

    [Theory]
    [InlineData(UnitOfMeasure.Piece, "штука")]
    [InlineData(UnitOfMeasure.Kilowatt, "кВт")]
    [InlineData(UnitOfMeasure.Kilogram, "кг")]
    [InlineData(UnitOfMeasure.Millimeter, "миллиметр")]
    [InlineData(UnitOfMeasure.Meter, "метр")]
    [InlineData(UnitOfMeasure.Liter, "литр")]
    [InlineData(UnitOfMeasure.SquareMillimeter, "мм2")]
    [InlineData(UnitOfMeasure.SquareMeter, "м2")]
    [InlineData(UnitOfMeasure.CubicMeter, "м3")]
    [InlineData(UnitOfMeasure.LitersPerMinute, "л/мин")]
    [InlineData(UnitOfMeasure.CubicMetersPerHour, "м3/час")]
    public void GetDisplayName_ReturnsExpectedRussianName(UnitOfMeasure unit, string expected)
    {
        Assert.Equal(expected, unit.GetDisplayName());
    }

    [Fact]
    public void GetDisplayName_IsNotEmpty_ForAllValues()
    {
        foreach (var unit in Enum.GetValues<UnitOfMeasure>())
        {
            Assert.False(string.IsNullOrWhiteSpace(unit.GetDisplayName()),
                $"DisplayName for {unit} should not be empty");
        }
    }
}
