using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;
using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Exceptions;
using PnMaterials.Domain.Repositories;
using PnMaterials.WebApi.Authorization;

namespace PnMaterials.WebApi.Controllers;

[ApiController]
[Route("api/material-groups")]
public sealed class MaterialGroupsController : ControllerBase
{
    private readonly IMaterialGroupRepository _repository;

    public MaterialGroupsController(IMaterialGroupRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.Policies.MaterialsRead)]
    public async Task<ApiResponse<IReadOnlyList<MaterialGroupDto>>> GetAllAsync()
    {
        var groups = await _repository.GetAllAsync();
        var dtos = groups.Select(ToDto).ToList();
        return ApiResponse<IReadOnlyList<MaterialGroupDto>>.Ok(dtos);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = PolicyNames.Policies.MaterialsRead)]
    public async Task<ApiResponse<MaterialGroupDto>> GetByIdAsync(Guid id)
    {
        var group = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Группа материалов", id);

        return ApiResponse<MaterialGroupDto>.Ok(ToDto(group));
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Policies.MaterialsWrite)]
    public async Task<ApiResponse<MaterialGroupDto>> CreateAsync([FromBody] CreateMaterialGroupDto dto)
    {
        var group = new MaterialGroup(Guid.NewGuid(), dto.Name, dto.Description);
        await _repository.AddAsync(group);
        return ApiResponse<MaterialGroupDto>.Ok(ToDto(group));
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = PolicyNames.Policies.MaterialsWrite)]
    public async Task<ApiResponse<MaterialGroupDto>> UpdateAsync(Guid id, [FromBody] UpdateMaterialGroupDto dto)
    {
        var group = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Группа материалов", id);

        group.Update(dto.Name, dto.Description);
        await _repository.UpdateAsync(group);
        return ApiResponse<MaterialGroupDto>.Ok(ToDto(group));
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = PolicyNames.Policies.MaterialsWrite)]
    public async Task<ApiResponse<object?>> DeleteAsync(Guid id)
    {
        _ = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException("Группа материалов", id);

        await _repository.DeleteAsync(id);
        return ApiResponse<object?>.Ok(null);
    }

    private static MaterialGroupDto ToDto(MaterialGroup g) => new()
    {
        Id = g.Id,
        Name = g.Name,
        Description = g.Description
    };
}
