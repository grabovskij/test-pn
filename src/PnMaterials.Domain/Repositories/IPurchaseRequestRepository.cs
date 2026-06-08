using PnMaterials.Domain.Entities;

namespace PnMaterials.Domain.Repositories;

public interface IPurchaseRequestRepository
{
    Task<PurchaseRequest?> GetByNumberAsync(string number);
    Task<IReadOnlyList<PurchaseRequest>> GetAllAsync();

    /// <summary>
    /// Создаёт заявку с автоматически сгенерированным номером (через <see cref="Services.IRequestNumberGenerator"/>)
    /// и проставленной датой создания. Если <paramref name="deliveryDate"/> равен null — используется сегодня + 1 месяц.
    /// </summary>
    Task<PurchaseRequest> AddAsync(DateTime? deliveryDate, IReadOnlyList<PurchaseRequestItem> items);

    Task UpdateAsync(PurchaseRequest request);

    /// <summary>
    /// Фильтрация заявок по набору необязательных критериев.
    /// </summary>
    Task<IReadOnlyList<PurchaseRequest>> FilterAsync(
        IReadOnlyList<string>? numbers,
        IReadOnlyList<string>? materialCodes,
        string? materialNamePattern,
        DateTime? deliveryDateFrom,
        DateTime? deliveryDateTo,
        string? status,
        bool statusNotEqual);
}
