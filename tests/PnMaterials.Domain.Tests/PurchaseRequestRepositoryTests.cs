using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Enums;
using PnMaterials.Domain.Services;
using PnMaterials.Infrastructure.Repositories;

namespace PnMaterials.Domain.Tests;

public class PurchaseRequestRepositoryTests
{
    private static InMemoryPurchaseRequestRepository CreateRepo(long? lastUsedNumber = null)
    {
        var generator = new SequentialRequestNumberGenerator(lastUsedNumber);
        return new InMemoryPurchaseRequestRepository(generator);
    }

    private static IReadOnlyList<PurchaseRequestItem> CreateItems() =>
    [
        new PurchaseRequestItem("10000001", "Труба стальная", UnitOfMeasure.Meter, 100, null)
    ];

    [Fact]
    public async Task Add_AssignsTenDigitNumberStartingFrom5000000000()
    {
        var repo = CreateRepo();

        var request = await repo.AddAsync(null, CreateItems());

        Assert.Equal(10, request.Number.Length);
        Assert.True(request.Number.All(char.IsDigit));
        Assert.Equal("5000000000", request.Number);
    }

    [Fact]
    public async Task TwoAdds_GiveAscendingNumbers()
    {
        var repo = CreateRepo();

        var r1 = await repo.AddAsync(null, CreateItems());
        var r2 = await repo.AddAsync(null, CreateItems());

        Assert.NotEqual(r1.Number, r2.Number);
        Assert.True(long.Parse(r2.Number) > long.Parse(r1.Number));
    }

    [Fact]
    public async Task Add_WithNullDeliveryDate_DefaultsToTodayPlusOneMonth()
    {
        var repo = CreateRepo();

        var request = await repo.AddAsync(null, CreateItems());

        var expected = DateTime.UtcNow.AddMonths(1).Date;
        Assert.Equal(expected, request.DeliveryDate.Date);
    }

    [Fact]
    public async Task Add_ThenGetByNumber_ReturnsRequest()
    {
        var repo = CreateRepo();
        var deliveryDate = DateTime.UtcNow.AddDays(10);

        var added = await repo.AddAsync(deliveryDate, CreateItems());
        var result = await repo.GetByNumberAsync(added.Number);

        Assert.NotNull(result);
        Assert.Equal(added.Number, result.Number);
        Assert.Equal(RequestStatus.Created, result.Status);
        Assert.Single(result.Items);
    }

    [Fact]
    public async Task GetByNumber_NonExistent_ReturnsNull()
    {
        var repo = CreateRepo();

        var result = await repo.GetByNumberAsync("5000000000");

        Assert.Null(result);
    }

    [Fact]
    public async Task Update_SavesNewStatus()
    {
        var repo = CreateRepo();

        var request = await repo.AddAsync(null, CreateItems());
        Assert.Equal(RequestStatus.Created, request.Status);

        request.ChangeStatus(RequestStatus.InProgress);
        await repo.UpdateAsync(request);

        var result = await repo.GetByNumberAsync(request.Number);

        Assert.NotNull(result);
        Assert.Equal(RequestStatus.InProgress, result.Status);
    }

    [Fact]
    public async Task GetAll_ReturnsAllAdded()
    {
        var repo = CreateRepo();

        await repo.AddAsync(null, CreateItems());
        await repo.AddAsync(null, CreateItems());

        var all = await repo.GetAllAsync();

        Assert.Equal(2, all.Count);
    }
}
