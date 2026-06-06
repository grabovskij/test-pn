using PnMaterials.Domain.Enums;
using PnMaterials.Domain.Exceptions;

namespace PnMaterials.Domain.Entities;

public sealed class PurchaseRequest
{
    private static readonly HashSet<(RequestStatus From, RequestStatus To)> AllowedTransitions =
    [
        (RequestStatus.Created, RequestStatus.InProgress),
        (RequestStatus.Created, RequestStatus.Deleted),
        (RequestStatus.InProgress, RequestStatus.Purchased),
        (RequestStatus.InProgress, RequestStatus.Deleted),
        (RequestStatus.Purchased, RequestStatus.InProgress),
        (RequestStatus.Purchased, RequestStatus.Deleted),
        (RequestStatus.Deleted, RequestStatus.Created),
    ];

    public string Number { get; }
    public DateTime CreatedAt { get; }
    public DateTime DeliveryDate { get; private set; }
    public RequestStatus Status { get; private set; }

    private readonly List<PurchaseRequestItem> _items;
    public IReadOnlyList<PurchaseRequestItem> Items => _items;

    /// <summary>Конструктор для EF Core (материализация из БД).</summary>
#pragma warning disable CS8618
    private PurchaseRequest() { _items = []; }
#pragma warning restore CS8618

    public PurchaseRequest(
        string number,
        DateTime createdAt,
        DateTime deliveryDate,
        IReadOnlyList<PurchaseRequestItem> items)
    {
        if (string.IsNullOrWhiteSpace(number) || number.Length != 10 || !number.All(char.IsDigit))
            throw new DomainValidationException("number", "Номер заявки должен состоять из 10 цифр");

        if (items.Count == 0)
            throw new DomainValidationException("items", "Заявка должна содержать хотя бы одну позицию");

        ValidateDeliveryDate(deliveryDate, createdAt);

        Number = number;
        CreatedAt = createdAt;
        DeliveryDate = deliveryDate;
        Status = RequestStatus.Created;
        _items = [..items];
    }

    /// <summary>Изменить дату поставки (не может быть в прошлом относительно текущей даты).</summary>
    public void UpdateDeliveryDate(DateTime newDate)
    {
        ValidateDeliveryDate(newDate, DateTime.UtcNow);
        DeliveryDate = newDate;
    }

    /// <summary>
    /// Переход статуса по таблице допустимых переходов.
    /// Недопустимый переход → <see cref="InvalidStatusTransitionException"/>.
    /// </summary>
    public void ChangeStatus(RequestStatus target)
    {
        if (!AllowedTransitions.Contains((Status, target)))
            throw new InvalidStatusTransitionException(Status, target);

        Status = target;
    }

    private static void ValidateDeliveryDate(DateTime deliveryDate, DateTime referenceDate)
    {
        if (deliveryDate.Date < referenceDate.Date)
            throw new DomainValidationException("deliveryDate", "Дата поставки не может быть в прошлом");
    }
}
