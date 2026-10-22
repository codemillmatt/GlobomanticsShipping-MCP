using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Providers.Swiftline;

public static class SwiftlineServiceCodes
{
    public static IReadOnlyList<ServiceOption> All { get; } =
    [
        new("GC-2H", "Two-hour courier", ServiceLevel.SameDay, TransitDays: 0),
        new("GC-SD", "Same-day courier", ServiceLevel.SameDay, TransitDays: 0),
        new("GC-ND", "Next-day courier", ServiceLevel.Express, TransitDays: 1),
    ];
}
