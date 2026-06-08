using Microsoft.EntityFrameworkCore;
using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Repositories;
using PnMaterials.Infrastructure.Data;

namespace PnMaterials.Infrastructure.Repositories;

public sealed class EfPurchaseRequestRepository : IPurchaseRequestRepository
{
    private readonly PnMaterialsDbContext _context;

    public EfPurchaseRequestRepository(PnMaterialsDbContext context)
    {
        _context = context;
    }

    public async Task<PurchaseRequest?> GetByNumberAsync(string number)
        => await _context.PurchaseRequests
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Number == number);

    public async Task<IReadOnlyList<PurchaseRequest>> GetAllAsync()
        => await _context.PurchaseRequests
            .Include(r => r.Items)
            .ToListAsync();

    public async Task<PurchaseRequest> AddAsync(DateTime? deliveryDate, IReadOnlyList<PurchaseRequestItem> items)
    {
        var connection = _context.Database.GetDbConnection();
        await _context.Database.OpenConnectionAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT NEXT VALUE FOR RequestNumberSequence";
        var nextValue = (long)(await command.ExecuteScalarAsync())!;

        var number = nextValue.ToString("D10");
        var createdAt = DateTime.UtcNow;
        var effectiveDeliveryDate = deliveryDate ?? createdAt.AddMonths(1);

        var request = new PurchaseRequest(number, createdAt, effectiveDeliveryDate, items);

        _context.PurchaseRequests.Add(request);
        await _context.SaveChangesAsync();

        return request;
    }

    public async Task UpdateAsync(PurchaseRequest request)
    {
        _context.PurchaseRequests.Update(request);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<PurchaseRequest>> FilterAsync(
        IReadOnlyList<string>? numbers,
        IReadOnlyList<string>? materialCodes,
        string? materialNamePattern,
        DateTime? deliveryDateFrom,
        DateTime? deliveryDateTo,
        string? status,
        bool statusNotEqual)
    {
        var query = _context.PurchaseRequests
            .Include(r => r.Items)
            .AsQueryable();

        if (numbers is { Count: > 0 })
            query = query.Where(r => numbers.Contains(r.Number));

        if (materialCodes is { Count: > 0 })
            query = query.Where(r => r.Items.Any(i => materialCodes.Contains(i.MaterialCode)));

        if (!string.IsNullOrWhiteSpace(materialNamePattern))
        {
            var likePattern = materialNamePattern.Trim().Replace('*', '%');
            query = query.Where(r => r.Items.Any(i =>
                EF.Functions.Like(i.MaterialName, likePattern)));
        }

        if (deliveryDateFrom.HasValue)
            query = query.Where(r => r.DeliveryDate >= deliveryDateFrom.Value.Date);

        if (deliveryDateTo.HasValue)
            query = query.Where(r => r.DeliveryDate <= deliveryDateTo.Value.Date);

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<PnMaterials.Domain.Enums.RequestStatus>(status, ignoreCase: true, out var parsed))
        {
            query = statusNotEqual
                ? query.Where(r => r.Status != parsed)
                : query.Where(r => r.Status == parsed);
        }

        return await query.ToListAsync();
    }
}
