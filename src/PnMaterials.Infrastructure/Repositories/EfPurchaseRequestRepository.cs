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
        var nextValue = await _context.Database
            .SqlQueryRaw<long>("SELECT NEXT VALUE FOR RequestNumberSequence AS [Value]")
            .FirstAsync();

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
}
