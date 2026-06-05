using PnMaterials.Domain.Exceptions;

namespace PnMaterials.Domain.Entities;

public sealed class MaterialGroup
{
    public Guid Id { get; }
    public string Name { get; private set; }
    public string Description { get; private set; }

    public MaterialGroup(Guid id, string name, string description)
    {
        Id = id;
        Name = ValidateName(name);
        Description = ValidateDescription(description);
    }

    public void Update(string name, string description)
    {
        Name = ValidateName(name);
        Description = ValidateDescription(description);
    }

    private static string ValidateName(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainValidationException("name", "Наименование группы обязательно");

        if (value.Length > 40)
            throw new DomainValidationException("name", "Наименование группы не должно превышать 40 символов");

        return value;
    }

    private static string ValidateDescription(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainValidationException("description", "Описание группы обязательно");

        if (value.Length > 200)
            throw new DomainValidationException("description", "Описание группы не должно превышать 200 символов");

        return value;
    }
}
