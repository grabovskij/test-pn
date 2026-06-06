using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Services.Api;

/// <summary>
/// In-memory заглушка <see cref="IMaterialGroupApiClient"/>
/// для автономной работы UI без запущенного WebApi.
/// </summary>
internal sealed class StubMaterialGroupApiClient : IMaterialGroupApiClient
{
    private readonly List<MaterialGroupDto> _groups = new()
    {
        new() { Id = Guid.NewGuid(), Name = "Электротехнические", Description = "Кабели, провода, электрокомпоненты" },
        new() { Id = Guid.NewGuid(), Name = "Крепёж", Description = "Болты, гайки, шайбы, саморезы" },
        new() { Id = Guid.NewGuid(), Name = "Трубопроводная арматура", Description = "Задвижки, клапаны, фланцы" },
    };

    public Task<Result<IReadOnlyList<MaterialGroupDto>>> GetAllAsync()
        => Task.FromResult(Result<IReadOnlyList<MaterialGroupDto>>.Success(_groups.AsReadOnly()));

    public Task<Result<MaterialGroupDto>> GetByIdAsync(Guid id)
    {
        var group = _groups.FirstOrDefault(g => g.Id == id);
        if (group is null)
            return Task.FromResult(Result<MaterialGroupDto>.Failure(
                new() { Code = "not_found", Message = "Группа не найдена" }));

        return Task.FromResult(Result<MaterialGroupDto>.Success(group));
    }

    public Task<Result<MaterialGroupDto>> CreateAsync(CreateMaterialGroupDto dto)
    {
        var created = new MaterialGroupDto { Id = Guid.NewGuid(), Name = dto.Name, Description = dto.Description };
        _groups.Add(created);
        return Task.FromResult(Result<MaterialGroupDto>.Success(created));
    }

    public Task<Result<MaterialGroupDto>> UpdateAsync(Guid id, UpdateMaterialGroupDto dto)
    {
        var index = _groups.FindIndex(g => g.Id == id);
        if (index < 0)
            return Task.FromResult(Result<MaterialGroupDto>.Failure(
                new() { Code = "not_found", Message = "Группа не найдена" }));

        var updated = new MaterialGroupDto { Id = id, Name = dto.Name, Description = dto.Description };
        _groups[index] = updated;
        return Task.FromResult(Result<MaterialGroupDto>.Success(updated));
    }

    public Task<Result<object?>> DeleteAsync(Guid id)
    {
        _groups.RemoveAll(g => g.Id == id);
        return Task.FromResult(Result<object?>.Success(null));
    }
}
