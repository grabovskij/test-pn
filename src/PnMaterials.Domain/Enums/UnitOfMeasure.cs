namespace PnMaterials.Domain.Enums;

/// <summary>
/// Нередактируемый справочник единиц измерения (#1574).
/// </summary>
public enum UnitOfMeasure
{
    Piece,
    Kilowatt,
    Kilogram,
    Millimeter,
    Meter,
    Liter,
    SquareMillimeter,
    SquareMeter,
    CubicMeter,
    LitersPerMinute,
    CubicMetersPerHour
}

public static class UnitOfMeasureExtensions
{
    private static readonly Dictionary<UnitOfMeasure, string> DisplayNames = new()
    {
        [UnitOfMeasure.Piece] = "штука",
        [UnitOfMeasure.Kilowatt] = "кВт",
        [UnitOfMeasure.Kilogram] = "кг",
        [UnitOfMeasure.Millimeter] = "миллиметр",
        [UnitOfMeasure.Meter] = "метр",
        [UnitOfMeasure.Liter] = "литр",
        [UnitOfMeasure.SquareMillimeter] = "мм2",
        [UnitOfMeasure.SquareMeter] = "м2",
        [UnitOfMeasure.CubicMeter] = "м3",
        [UnitOfMeasure.LitersPerMinute] = "л/мин",
        [UnitOfMeasure.CubicMetersPerHour] = "м3/час",
    };

    /// <summary>Русское отображаемое имя единицы измерения.</summary>
    public static string GetDisplayName(this UnitOfMeasure unit)
        => DisplayNames[unit];
}
