using PnMaterials.Domain.Entities;
using PnMaterials.Domain.Enums;
using PnMaterials.Domain.Exceptions;

namespace PnMaterials.Domain.Tests;

public class PurchaseRequestTests
{
    private static readonly DateTime Now = DateTime.UtcNow;
    private static readonly DateTime FutureDate = Now.AddMonths(1).Date;

    private static PurchaseRequestItem ValidItem() =>
        new("10000001", "Болт М8", UnitOfMeasure.Piece, 10m, null);

    private static PurchaseRequest CreateValid(
        string number = "5000000000",
        DateTime? createdAt = null,
        DateTime? deliveryDate = null,
        IReadOnlyList<PurchaseRequestItem>? items = null)
    {
        return new PurchaseRequest(
            number,
            createdAt ?? Now,
            deliveryDate ?? FutureDate,
            items ?? [ValidItem()]);
    }

    // --- Создание ---

    [Fact]
    public void Constructor_ValidData_StatusIsCreated()
    {
        var request = CreateValid();
        Assert.Equal(RequestStatus.Created, request.Status);
    }

    [Fact]
    public void Constructor_ValidData_CreatedAtIsSet()
    {
        var request = CreateValid();
        Assert.Equal(Now, request.CreatedAt);
    }

    [Fact]
    public void Constructor_DefaultDeliveryDate_IsOneMonthFromNow()
    {
        var request = CreateValid(deliveryDate: FutureDate);
        Assert.Equal(FutureDate, request.DeliveryDate);
    }

    // --- Валидация ---

    [Fact]
    public void Constructor_DeliveryDateInPast_Throws()
    {
        var pastDate = Now.AddDays(-1).Date;

        var ex = Assert.Throws<DomainValidationException>(
            () => CreateValid(deliveryDate: pastDate));

        Assert.Equal("deliveryDate", ex.Field);
    }

    [Fact]
    public void Constructor_EmptyItems_Throws()
    {
        var ex = Assert.Throws<DomainValidationException>(
            () => CreateValid(items: []));

        Assert.Equal("items", ex.Field);
    }

    [Fact]
    public void UpdateDeliveryDate_PastDate_Throws()
    {
        var request = CreateValid();
        var pastDate = DateTime.UtcNow.AddDays(-1).Date;

        var ex = Assert.Throws<DomainValidationException>(
            () => request.UpdateDeliveryDate(pastDate));

        Assert.Equal("deliveryDate", ex.Field);
    }

    [Fact]
    public void UpdateDeliveryDate_FutureDate_Updates()
    {
        var request = CreateValid();
        var newDate = DateTime.UtcNow.AddMonths(2).Date;

        request.UpdateDeliveryDate(newDate);

        Assert.Equal(newDate, request.DeliveryDate);
    }

    // --- Стейт-машина: допустимые переходы ---

    [Theory]
    [InlineData(RequestStatus.Created, RequestStatus.InProgress)]
    [InlineData(RequestStatus.Created, RequestStatus.Deleted)]
    [InlineData(RequestStatus.InProgress, RequestStatus.Purchased)]
    [InlineData(RequestStatus.InProgress, RequestStatus.Deleted)]
    [InlineData(RequestStatus.Purchased, RequestStatus.InProgress)]
    [InlineData(RequestStatus.Purchased, RequestStatus.Deleted)]
    [InlineData(RequestStatus.Deleted, RequestStatus.Created)]
    public void ChangeStatus_AllowedTransition_Succeeds(RequestStatus from, RequestStatus to)
    {
        var request = CreateValid();
        BringToStatus(request, from);

        request.ChangeStatus(to);

        Assert.Equal(to, request.Status);
    }

    // --- Стейт-машина: недопустимые переходы ---

    [Theory]
    [InlineData(RequestStatus.Created, RequestStatus.Purchased)]
    [InlineData(RequestStatus.Purchased, RequestStatus.Created)]
    [InlineData(RequestStatus.Deleted, RequestStatus.InProgress)]
    [InlineData(RequestStatus.Deleted, RequestStatus.Purchased)]
    [InlineData(RequestStatus.InProgress, RequestStatus.Created)]
    [InlineData(RequestStatus.Purchased, RequestStatus.Purchased)]
    [InlineData(RequestStatus.Created, RequestStatus.Created)]
    public void ChangeStatus_DisallowedTransition_Throws(RequestStatus from, RequestStatus to)
    {
        var request = CreateValid();
        BringToStatus(request, from);

        var ex = Assert.Throws<InvalidStatusTransitionException>(
            () => request.ChangeStatus(to));

        Assert.Equal(from, ex.From);
        Assert.Equal(to, ex.To);
    }

    // --- Вспомогательный метод: привести заявку к нужному статусу ---

    private static void BringToStatus(PurchaseRequest request, RequestStatus target)
    {
        if (request.Status == target) return;

        // Пути достижения каждого статуса из Created
        switch (target)
        {
            case RequestStatus.Created:
                break;
            case RequestStatus.InProgress:
                request.ChangeStatus(RequestStatus.InProgress);
                break;
            case RequestStatus.Purchased:
                request.ChangeStatus(RequestStatus.InProgress);
                request.ChangeStatus(RequestStatus.Purchased);
                break;
            case RequestStatus.Deleted:
                request.ChangeStatus(RequestStatus.Deleted);
                break;
        }
    }
}
