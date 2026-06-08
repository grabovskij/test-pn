using PnMaterials.Contracts;
using PnMaterials.Contracts.Dto;

namespace PnMaterials.Client.Services.Api;

/// <summary>
/// In-memory заглушка <see cref="IPurchaseRequestApiClient"/>
/// для автономной работы UI без запущенного WebApi.
/// </summary>
internal sealed class StubPurchaseRequestApiClient : IPurchaseRequestApiClient
{
    private readonly List<PurchaseRequestDto> _requests = new()
    {
        new()
        {
            Number = "5000000001",
            CreatedAt = DateTime.Now.AddDays(-5),
            DeliveryDate = DateTime.Now.AddMonths(1),
            Status = "Created",
            Items = new List<PurchaseRequestItemDto>
            {
                new() { MaterialCode = "10000001", MaterialName = "Кабель ВВГнг 3x2.5", Unit = "Meter", Quantity = 500, Note = "Для цеха №3" },
                new() { MaterialCode = "10000002", MaterialName = "Болт М10x40", Unit = "Piece", Quantity = 200, Note = null },
            }
        },
        new()
        {
            Number = "5000000002",
            CreatedAt = DateTime.Now.AddDays(-2),
            DeliveryDate = DateTime.Now.AddMonths(1).AddDays(10),
            Status = "InProgress",
            Items = new List<PurchaseRequestItemDto>
            {
                new() { MaterialCode = "10000003", MaterialName = "Задвижка Ду50", Unit = "Piece", Quantity = 3, Note = "Срочно" },
            }
        },
    };

    private static readonly Dictionary<string, HashSet<string>> AllowedTransitions = new()
    {
        ["Created"] = new() { "InProgress", "Deleted" },
        ["InProgress"] = new() { "Purchased", "Deleted" },
        ["Purchased"] = new() { "InProgress", "Deleted" },
        ["Deleted"] = new() { "Created" },
    };

    public Task<Result<IReadOnlyList<PurchaseRequestDto>>> GetAllAsync()
        => Task.FromResult(Result<IReadOnlyList<PurchaseRequestDto>>.Success(_requests.AsReadOnly()));

    public Task<Result<PurchaseRequestDto>> GetByNumberAsync(string number)
    {
        var request = _requests.FirstOrDefault(r => r.Number == number);
        if (request is null)
            return Task.FromResult(Result<PurchaseRequestDto>.Failure(
                new ApiError { Code = ErrorCodes.NotFound, Message = "Заявка не найдена" }));

        return Task.FromResult(Result<PurchaseRequestDto>.Success(request));
    }

    public Task<Result<PurchaseRequestDto>> CreateAsync(CreatePurchaseRequestDto dto)
    {
        var number = $"{5000000000 + _requests.Count + 1}";
        var created = new PurchaseRequestDto
        {
            Number = number,
            CreatedAt = DateTime.Now,
            DeliveryDate = dto.DeliveryDate ?? DateTime.Now.AddMonths(1),
            Status = "Created",
            Items = dto.Items.Select(i => new PurchaseRequestItemDto
            {
                MaterialCode = i.MaterialCode,
                MaterialName = i.MaterialName,
                Unit = i.Unit,
                Quantity = i.Quantity,
                Note = i.Note,
            }).ToList()
        };
        _requests.Add(created);
        return Task.FromResult(Result<PurchaseRequestDto>.Success(created));
    }

    public Task<Result<PurchaseRequestDto>> UpdateAsync(string number, UpdatePurchaseRequestDto dto)
    {
        var index = _requests.FindIndex(r => r.Number == number);
        if (index < 0)
            return Task.FromResult(Result<PurchaseRequestDto>.Failure(
                new ApiError { Code = ErrorCodes.NotFound, Message = "Заявка не найдена" }));

        if (dto.DeliveryDate.Date < DateTime.Today)
            return Task.FromResult(Result<PurchaseRequestDto>.Failure(
                new ApiError
                {
                    Code = ErrorCodes.ValidationError,
                    Message = "Дата поставки не может быть в прошлом",
                    ValidationErrors = new List<ValidationFailure>
                    {
                        new() { Field = "deliveryDate", Message = "Дата поставки не может быть в прошлом" }
                    }
                }));

        var old = _requests[index];
        var updated = new PurchaseRequestDto
        {
            Number = old.Number,
            CreatedAt = old.CreatedAt,
            DeliveryDate = dto.DeliveryDate,
            Status = old.Status,
            Items = old.Items,
        };
        _requests[index] = updated;
        return Task.FromResult(Result<PurchaseRequestDto>.Success(updated));
    }

    public Task<Result<PurchaseRequestDto>> ChangeStatusAsync(string number, ChangeStatusDto dto)
    {
        var index = _requests.FindIndex(r => r.Number == number);
        if (index < 0)
            return Task.FromResult(Result<PurchaseRequestDto>.Failure(
                new ApiError { Code = ErrorCodes.NotFound, Message = "Заявка не найдена" }));

        var old = _requests[index];
        if (!AllowedTransitions.TryGetValue(old.Status, out var allowed) || !allowed.Contains(dto.Status))
            return Task.FromResult(Result<PurchaseRequestDto>.Failure(
                new ApiError
                {
                    Code = ErrorCodes.InvalidStatusTransition,
                    Message = $"Недопустимый переход статуса: {old.Status} → {dto.Status}"
                }));

        var updated = new PurchaseRequestDto
        {
            Number = old.Number,
            CreatedAt = old.CreatedAt,
            DeliveryDate = old.DeliveryDate,
            Status = dto.Status,
            Items = old.Items,
        };
        _requests[index] = updated;
        return Task.FromResult(Result<PurchaseRequestDto>.Success(updated));
    }

    public Task<Result<IReadOnlyList<PurchaseRequestReportRowDto>>> GetReportAsync(PurchaseRequestFilterDto filter)
    {
        var query = _requests.AsEnumerable();

        if (filter.Numbers is { Count: > 0 })
        {
            var set = new HashSet<string>(filter.Numbers);
            query = query.Where(r => set.Contains(r.Number));
        }

        if (filter.MaterialCodes is { Count: > 0 })
        {
            var set = new HashSet<string>(filter.MaterialCodes);
            query = query.Where(r => r.Items.Any(i => set.Contains(i.MaterialCode)));
        }

        if (!string.IsNullOrWhiteSpace(filter.MaterialNamePattern))
        {
            var pattern = filter.MaterialNamePattern.Trim().Replace("*", "");
            query = query.Where(r => r.Items.Any(i =>
                i.MaterialName.Contains(pattern, StringComparison.OrdinalIgnoreCase)));
        }

        if (filter.DeliveryDateFrom.HasValue)
            query = query.Where(r => r.DeliveryDate.Date >= filter.DeliveryDateFrom.Value.Date);

        if (filter.DeliveryDateTo.HasValue)
            query = query.Where(r => r.DeliveryDate.Date <= filter.DeliveryDateTo.Value.Date);

        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            query = filter.StatusNotEqual
                ? query.Where(r => !r.Status.Equals(filter.Status, StringComparison.OrdinalIgnoreCase))
                : query.Where(r => r.Status.Equals(filter.Status, StringComparison.OrdinalIgnoreCase));
        }

        IReadOnlyList<PurchaseRequestReportRowDto> rows = query.Select(r => new PurchaseRequestReportRowDto
        {
            Number = r.Number,
            DeliveryDate = r.DeliveryDate,
            Status = r.Status
        }).ToList();

        return Task.FromResult(Result<IReadOnlyList<PurchaseRequestReportRowDto>>.Success(rows));
    }
}
