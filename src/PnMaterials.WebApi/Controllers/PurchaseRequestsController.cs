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
[Route("api/purchase-requests")]
public sealed class PurchaseRequestsController : ControllerBase
{
    private readonly IPurchaseRequestRepository _repository;

    public PurchaseRequestsController(IPurchaseRequestRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    [Authorize(Policy = PolicyNames.Policies.RequestsRead)]
    public async Task<ApiResponse<IReadOnlyList<PurchaseRequestDto>>> GetAllAsync()
    {
        var requests = await _repository.GetAllAsync();
        var dtos = requests.Select(ToDto).ToList();
        return ApiResponse<IReadOnlyList<PurchaseRequestDto>>.Ok(dtos);
    }

    [HttpGet("{number}")]
    [Authorize(Policy = PolicyNames.Policies.RequestsRead)]
    public async Task<ApiResponse<PurchaseRequestDto>> GetByNumberAsync(string number)
    {
        var request = await _repository.GetByNumberAsync(number)
            ?? throw new NotFoundException("Заявка на закупку", number);

        return ApiResponse<PurchaseRequestDto>.Ok(ToDto(request));
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Policies.RequestsWrite)]
    public async Task<ApiResponse<PurchaseRequestDto>> CreateAsync([FromBody] CreatePurchaseRequestDto dto)
    {
        var items = dto.Items.Select(i =>
        {
            var unit = ParseUnit(i.Unit);
            return new PurchaseRequestItem(i.MaterialCode, i.MaterialName, unit, i.Quantity, i.Note);
        }).ToList();

        var request = await _repository.AddAsync(dto.DeliveryDate, items);
        return ApiResponse<PurchaseRequestDto>.Ok(ToDto(request));
    }

    [HttpPut("{number}")]
    [Authorize(Policy = PolicyNames.Policies.RequestsWrite)]
    public async Task<ApiResponse<PurchaseRequestDto>> UpdateAsync(string number, [FromBody] UpdatePurchaseRequestDto dto)
    {
        var request = await _repository.GetByNumberAsync(number)
            ?? throw new NotFoundException("Заявка на закупку", number);

        request.UpdateDeliveryDate(dto.DeliveryDate);
        await _repository.UpdateAsync(request);
        return ApiResponse<PurchaseRequestDto>.Ok(ToDto(request));
    }

    [HttpPost("report")]
    [Authorize(Policy = PolicyNames.Policies.RequestsRead)]
    public async Task<ApiResponse<IReadOnlyList<PurchaseRequestReportRowDto>>> GetReportAsync(
        [FromBody] PurchaseRequestFilterDto filter)
    {
        var requests = await _repository.FilterAsync(
            filter.Numbers,
            filter.MaterialCodes,
            filter.MaterialNamePattern,
            filter.DeliveryDateFrom,
            filter.DeliveryDateTo,
            filter.Status,
            filter.StatusNotEqual);

        var rows = requests.Select(r => new PurchaseRequestReportRowDto
        {
            Number = r.Number,
            DeliveryDate = r.DeliveryDate,
            Status = r.Status.ToString()
        }).ToList();

        return ApiResponse<IReadOnlyList<PurchaseRequestReportRowDto>>.Ok(rows);
    }

    [HttpPost("{number}/status")]
    [Authorize(Policy = PolicyNames.Policies.RequestsChangeStatus)]
    public async Task<ApiResponse<PurchaseRequestDto>> ChangeStatusAsync(
        string number,
        [FromBody] ChangeStatusDto dto)
    {
        var request = await _repository.GetByNumberAsync(number)
            ?? throw new NotFoundException("Заявка на закупку", number);

        var targetStatus = ParseStatus(dto.Status);
        request.ChangeStatus(targetStatus);
        await _repository.UpdateAsync(request);
        return ApiResponse<PurchaseRequestDto>.Ok(ToDto(request));
    }

    private static RequestStatus ParseStatus(string value)
    {
        if (!Enum.TryParse<RequestStatus>(value, ignoreCase: true, out var status))
            throw new DomainValidationException("status", $"Недопустимый статус: {value}");

        return status;
    }

    private static UnitOfMeasure ParseUnit(string value)
    {
        if (!Enum.TryParse<UnitOfMeasure>(value, ignoreCase: true, out var unit))
            throw new DomainValidationException("unit", $"Недопустимая единица измерения: {value}");

        return unit;
    }

    private static PurchaseRequestDto ToDto(PurchaseRequest r) => new()
    {
        Number = r.Number,
        CreatedAt = r.CreatedAt,
        DeliveryDate = r.DeliveryDate,
        Status = r.Status.ToString(),
        Items = r.Items.Select(ItemToDto).ToList()
    };

    private static PurchaseRequestItemDto ItemToDto(PurchaseRequestItem i) => new()
    {
        MaterialCode = i.MaterialCode,
        MaterialName = i.MaterialName,
        Unit = i.Unit.ToString(),
        Quantity = i.Quantity,
        Note = i.Note
    };
}
