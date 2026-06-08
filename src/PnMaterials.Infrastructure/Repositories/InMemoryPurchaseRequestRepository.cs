using System.Collections.Concurrent;
using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Repositories;
using PnMaterials.Domain.Services;

namespace PnMaterials.Infrastructure.Repositories;

public sealed class InMemoryPurchaseRequestRepository : IPurchaseRequestRepository
{
    private readonly ConcurrentDictionary<string, PurchaseRequest> _store = new();
    private readonly IRequestNumberGenerator _numberGenerator;

    public InMemoryPurchaseRequestRepository(IRequestNumberGenerator numberGenerator)
    {
        _numberGenerator = numberGenerator;
    }

    public Task<PurchaseRequest?> GetByNumberAsync(string number)
    {
        _store.TryGetValue(number, out var request);
        return Task.FromResult(request);
    }

    public Task<IReadOnlyList<PurchaseRequest>> GetAllAsync()
    {
        IReadOnlyList<PurchaseRequest> result = _store.Values.ToList();
        return Task.FromResult(result);
    }

    public Task<PurchaseRequest> AddAsync(DateTime? deliveryDate, IReadOnlyList<PurchaseRequestItem> items)
    {
        var number = _numberGenerator.GenerateNext();
        var createdAt = DateTime.UtcNow;
        var effectiveDeliveryDate = deliveryDate ?? createdAt.AddMonths(1);

        var request = new PurchaseRequest(number, createdAt, effectiveDeliveryDate, items);

        if (!_store.TryAdd(number, request))
            throw new InvalidOperationException($"Заявка с номером {number} уже существует");

        return Task.FromResult(request);
    }

    public Task UpdateAsync(PurchaseRequest request)
    {
        if (!_store.ContainsKey(request.Number))
            throw new KeyNotFoundException($"Заявка с номером {request.Number} не найдена");

        _store[request.Number] = request;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<PurchaseRequest>> FilterAsync(
        IReadOnlyList<string>? numbers,
        IReadOnlyList<string>? materialCodes,
        string? materialNamePattern,
        DateTime? deliveryDateFrom,
        DateTime? deliveryDateTo,
        string? status,
        bool statusNotEqual)
    {
        var query = _store.Values.AsEnumerable();

        if (numbers is { Count: > 0 })
        {
            var set = new HashSet<string>(numbers);
            query = query.Where(r => set.Contains(r.Number));
        }

        if (materialCodes is { Count: > 0 })
        {
            var set = new HashSet<string>(materialCodes);
            query = query.Where(r => r.Items.Any(i => set.Contains(i.MaterialCode)));
        }

        if (!string.IsNullOrWhiteSpace(materialNamePattern))
        {
            var pattern = materialNamePattern.Trim();
            if (pattern.Contains('*'))
            {
                var parts = pattern.Split('*', StringSplitOptions.None);
                query = query.Where(r => r.Items.Any(i => MatchWildcard(i.MaterialName, parts)));
            }
            else
            {
                query = query.Where(r => r.Items.Any(i =>
                    i.MaterialName.Contains(pattern, StringComparison.OrdinalIgnoreCase)));
            }
        }

        if (deliveryDateFrom.HasValue)
            query = query.Where(r => r.DeliveryDate.Date >= deliveryDateFrom.Value.Date);

        if (deliveryDateTo.HasValue)
            query = query.Where(r => r.DeliveryDate.Date <= deliveryDateTo.Value.Date);

        if (!string.IsNullOrWhiteSpace(status))
        {
            if (Enum.TryParse<PnMaterials.Domain.Enums.RequestStatus>(status, ignoreCase: true, out var parsed))
            {
                query = statusNotEqual
                    ? query.Where(r => r.Status != parsed)
                    : query.Where(r => r.Status == parsed);
            }
        }

        IReadOnlyList<PurchaseRequest> result = query.ToList();
        return Task.FromResult(result);
    }

    private static bool MatchWildcard(string value, string[] parts)
    {
        var pos = 0;
        for (var i = 0; i < parts.Length; i++)
        {
            if (parts[i].Length == 0) continue;
            var idx = value.IndexOf(parts[i], pos, StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return false;
            if (i == 0 && idx != 0) return false;
            pos = idx + parts[i].Length;
        }
        if (parts[^1].Length > 0 && !value.EndsWith(parts[^1], StringComparison.OrdinalIgnoreCase))
            return false;
        return true;
    }
}
