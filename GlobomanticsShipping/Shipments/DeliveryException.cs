namespace GlobomanticsShipping.Shipments;

public sealed record DeliveryException(
    long Id,
    string Title,
    string Details,
    string RecommendedAction,
    int Priority,
    DateTimeOffset ReportedAt);
