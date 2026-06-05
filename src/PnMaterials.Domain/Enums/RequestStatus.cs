namespace PnMaterials.Domain.Enums;

/// <summary>
/// Статусы заявки на закупку (#1577).
/// Полные значения и допустимые переходы реализуются в задаче 5.
/// </summary>
public enum RequestStatus
{
    Created,
    InProgress,
    Purchased,
    Deleted
}

public static class RequestStatusExtensions
{
    private static readonly Dictionary<RequestStatus, string> Abbreviations = new()
    {
        [RequestStatus.Created] = "СЗДН",
        [RequestStatus.InProgress] = "ВРБТ",
        [RequestStatus.Purchased] = "ВПЛН",
        [RequestStatus.Deleted] = "УДЛН",
    };

    private static readonly Dictionary<RequestStatus, string> FullNames = new()
    {
        [RequestStatus.Created] = "Создана, но не передана в отдел снабжения",
        [RequestStatus.InProgress] = "Запущена в работу (передана в отдел снабжения на закупку)",
        [RequestStatus.Purchased] = "Закупка осуществлена",
        [RequestStatus.Deleted] = "Заявка удалена",
    };

    /// <summary>Аббревиатура статуса (СЗДН/ВРБТ/ВПЛН/УДЛН).</summary>
    public static string GetAbbreviation(this RequestStatus status)
        => Abbreviations[status];

    /// <summary>Полное значение статуса на русском.</summary>
    public static string GetFullName(this RequestStatus status)
        => FullNames[status];
}
