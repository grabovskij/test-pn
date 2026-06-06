using PnMaterials.Domain.Enums;
using PnMaterials.Domain.Exceptions;

namespace PnMaterials.Domain.Entities;

public sealed class PurchaseRequestItem
{
    /// <summary>Максимальное значение количества (8 знаков целой части).</summary>
    private const decimal MaxQuantity = 99_999_999m;

    public string MaterialCode { get; }
    public string MaterialName { get; }
    public UnitOfMeasure Unit { get; }
    public decimal Quantity { get; }
    public string? Note { get; }

    /// <summary>Конструктор для EF Core (материализация из БД).</summary>
#pragma warning disable CS8618
    private PurchaseRequestItem() { }
#pragma warning restore CS8618

    public PurchaseRequestItem(
        string materialCode,
        string materialName,
        UnitOfMeasure unit,
        decimal quantity,
        string? note)
    {
        if (string.IsNullOrWhiteSpace(materialCode))
            throw new DomainValidationException("materialCode", "Код материала (НН) обязателен");

        if (string.IsNullOrWhiteSpace(materialName))
            throw new DomainValidationException("materialName", "Наименование материала обязательно");

        if (quantity <= 0)
            throw new DomainValidationException("quantity", "Количество должно быть больше нуля");

        if (Math.Truncate(quantity) > MaxQuantity)
            throw new DomainValidationException("quantity", "Количество не должно превышать 8 знаков целой части");

        if (note is not null && note.Length > 200)
            throw new DomainValidationException("note", "Текст к позиции не должен превышать 200 символов");

        MaterialCode = materialCode;
        MaterialName = materialName;
        Unit = unit;
        Quantity = quantity;
        Note = note;
    }
}
