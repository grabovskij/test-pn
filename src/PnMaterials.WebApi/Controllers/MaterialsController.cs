using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;
using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Enums;
using PnMaterials.Domain.Exceptions;
using PnMaterials.Domain.Repositories;
using PnMaterials.WebApi.Authorization;

namespace PnMaterials.WebApi.Controllers;

[ApiController]
[Route("api/materials")]
public sealed class MaterialsController : ControllerBase
{
    private readonly IMaterialRepository _repository;

    public MaterialsController(IMaterialRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.Policies.MaterialsRead)]
    public async Task<ApiResponse<IReadOnlyList<MaterialDto>>> GetAllAsync()
    {
        var materials = await _repository.GetAllAsync();
        var dtos = materials.Select(ToDto).ToList();
        return ApiResponse<IReadOnlyList<MaterialDto>>.Ok(dtos);
    }

    [HttpGet("{code}")]
    [Authorize(Policy = PolicyNames.Policies.MaterialsRead)]
    public async Task<ApiResponse<MaterialDto>> GetByCodeAsync(string code)
    {
        var material = await _repository.GetByCodeAsync(code)
            ?? throw new NotFoundException("Материал", code);

        return ApiResponse<MaterialDto>.Ok(ToDto(material));
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Policies.MaterialsWrite)]
    public async Task<ApiResponse<MaterialDto>> CreateAsync([FromBody] CreateMaterialDto dto)
    {
        var unit = ParseUnit(dto.Unit);
        var material = await _repository.AddAsync(dto.Name, dto.Description, unit, dto.GroupId);
        return ApiResponse<MaterialDto>.Ok(ToDto(material));
    }

    [HttpPut("{code}")]
    [Authorize(Policy = PolicyNames.Policies.MaterialsWrite)]
    public async Task<ApiResponse<MaterialDto>> UpdateAsync(string code, [FromBody] UpdateMaterialDto dto)
    {
        var material = await _repository.GetByCodeAsync(code)
            ?? throw new NotFoundException("Материал", code);

        var unit = ParseUnit(dto.Unit);
        material.Update(dto.Name, dto.Description, unit, dto.GroupId);
        await _repository.UpdateAsync(material);
        return ApiResponse<MaterialDto>.Ok(ToDto(material));
    }

    [HttpDelete("{code}")]
    [Authorize(Policy = PolicyNames.Policies.MaterialsWrite)]
    public async Task<ApiResponse<object?>> DeleteAsync(string code)
    {
        _ = await _repository.GetByCodeAsync(code)
            ?? throw new NotFoundException("Материал", code);

        await _repository.DeleteAsync(code);
        return ApiResponse<object?>.Ok(null);
    }

    private static UnitOfMeasure ParseUnit(string value)
    {
        if (!Enum.TryParse<UnitOfMeasure>(value, ignoreCase: true, out var unit))
            throw new DomainValidationException("unit", $"Недопустимая единица измерения: {value}");

        return unit;
    }

    private static MaterialDto ToDto(Material m) => new()
    {
        Code = m.Code,
        Name = m.Name,
        Description = m.Description,
        Unit = m.Unit.ToString(),
        GroupId = m.GroupId
    };
}
