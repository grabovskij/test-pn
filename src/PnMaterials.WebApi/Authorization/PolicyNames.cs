namespace PnMaterials.WebApi.Authorization;

/// <summary>
/// Константы claim'ов и политик авторизации.
/// Реальная аутентификация (выдача/валидация токенов) подключается позже —
/// здесь закладывается только декларативный слой.
/// </summary>
public static class PolicyNames
{
    /// <summary>
    /// Имена claim'ов (прав), требуемых для операций.
    /// </summary>
    public static class Claims
    {
        public const string MaterialsRead = "materials.read";
        public const string MaterialsWrite = "materials.write";
        public const string RequestsRead = "requests.read";
        public const string RequestsWrite = "requests.write";
        public const string RequestsChangeStatus = "requests.change-status";
    }

    /// <summary>
    /// Имена политик авторизации, зарегистрированных в DI.
    /// Каждая политика требует наличия одноимённого claim'а у пользователя.
    /// </summary>
    public static class Policies
    {
        public const string MaterialsRead = "MaterialsRead";
        public const string MaterialsWrite = "MaterialsWrite";
        public const string RequestsRead = "RequestsRead";
        public const string RequestsWrite = "RequestsWrite";
        public const string RequestsChangeStatus = "RequestsChangeStatus";
    }
}
