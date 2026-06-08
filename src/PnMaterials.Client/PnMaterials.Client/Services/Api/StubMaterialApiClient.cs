using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Services.Api;

/// <summary>
/// In-memory заглушка <see cref="IMaterialApiClient"/>
/// для автономной работы UI без запущенного WebApi.
/// </summary>
internal sealed class StubMaterialApiClient : IMaterialApiClient
{
    private int _nextCode = 10000002;

    private readonly List<MaterialDto> _materials = new()
    {
        new() { Code = "10000001", Name = "Кабель ВВГнг 3×2.5", Description = "Кабель силовой", Unit = "Meter", GroupId = Guid.Empty },
    };

    public Task<Result<IReadOnlyList<MaterialDto>>> GetAllAsync()
        => Task.FromResult(Result<IReadOnlyList<MaterialDto>>.Success(_materials.AsReadOnly()));

    public Task<Result<MaterialDto>> GetByCodeAsync(string code)
    {
        var material = _materials.FirstOrDefault(m => m.Code == code);
        if (material is null)
            return Task.FromResult(Result<MaterialDto>.Failure(
                new() { Code = "not_found", Message = "Материал не найден" }));

        return Task.FromResult(Result<MaterialDto>.Success(material));
    }

    public Task<Result<MaterialDto>> CreateAsync(CreateMaterialDto dto)
    {
        var code = _nextCode++.ToString("D8");
        var created = new MaterialDto
        {
            Code = code,
            Name = dto.Name,
            Description = dto.Description,
            Unit = dto.Unit,
            GroupId = dto.GroupId,
        };
        _materials.Add(created);
        return Task.FromResult(Result<MaterialDto>.Success(created));
    }

    public Task<Result<MaterialDto>> UpdateAsync(string code, UpdateMaterialDto dto)
    {
        var index = _materials.FindIndex(m => m.Code == code);
        if (index < 0)
            return Task.FromResult(Result<MaterialDto>.Failure(
                new() { Code = "not_found", Message = "Материал не найден" }));

        var updated = new MaterialDto
        {
            Code = code,
            Name = dto.Name,
            Description = dto.Description,
            Unit = dto.Unit,
            GroupId = dto.GroupId,
        };
        _materials[index] = updated;
        return Task.FromResult(Result<MaterialDto>.Success(updated));
    }

    public Task<Result<object?>> DeleteAsync(string code)
    {
        _materials.RemoveAll(m => m.Code == code);
        return Task.FromResult(Result<object?>.Success(null));
    }
}
