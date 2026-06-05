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
}
