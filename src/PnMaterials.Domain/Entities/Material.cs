using PnMaterials.Domain.Enums;
using PnMaterials.Domain.Exceptions;

namespace PnMaterials.Domain.Entities;

public sealed class Material
{
    public string Code { get; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public UnitOfMeasure Unit { get; private set; }
    public Guid GroupId { get; private set; }

    public Material(string code, string name, string? description, UnitOfMeasure unit, Guid groupId)
    {
        Code = ValidateCode(code);
        Name = ValidateName(name);
        Description = ValidateDescription(description);
        Unit = unit;
        GroupId = groupId;
    }

    public void Update(string name, string? description, UnitOfMeasure unit, Guid groupId)
    {
        Name = ValidateName(name);
        Description = ValidateDescription(description);
        Unit = unit;
        GroupId = groupId;
    }

    private static string ValidateCode(string value)
    {
        if (value.Length != 8 || value[0] != '1' || !value.All(char.IsDigit))
            throw new DomainValidationException("code", "Код материала должен состоять из 8 цифр и начинаться на «1»");

        return value;
    }

    private static string ValidateName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainValidationException("name", "Наименование материала обязательно");

        if (value.Length > 40)
            throw new DomainValidationException("name", "Наименование материала не должно превышать 40 символов");

        return value;
    }

    private static string? ValidateDescription(string? value)
    {
        if (value is not null && value.Length > 200)
            throw new DomainValidationException("description", "Описание материала не должно превышать 200 символов");

        return value;
    }
}
