using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Providers.Swiftline;

public static class SwiftlineServiceCodes
{
    public static IReadOnlyList<ServiceOption> All { get; } =
    [
        new("SWL-2H", "Two-hour courier", ServiceLevel.SameDay, TransitDays: 0),
        new("SWL-SD", "Same-day courier", ServiceLevel.SameDay, TransitDays: 0),
        new("SWL-ND", "Next-day courier", ServiceLevel.Express, TransitDays: 1),
    ];
}
