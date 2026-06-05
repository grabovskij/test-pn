using PnMaterials.Domain.Enums;

namespace PnMaterials.Domain.Exceptions;

/// <summary>
/// Доменное исключение при недопустимом переходе статуса заявки.
/// Маппится на <c>invalid_status_transition</c> / HTTP 409 в слое WebApi (задача 8).
/// </summary>
public sealed class InvalidStatusTransitionException : Exception
{
    public RequestStatus From { get; }
    public RequestStatus To { get; }

    public InvalidStatusTransitionException(RequestStatus from, RequestStatus to)
        : base($"Недопустимый переход статуса: {from.GetAbbreviation()} → {to.GetAbbreviation()}")
    {
        From = from;
        To = to;
    }
}
