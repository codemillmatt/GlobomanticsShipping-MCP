using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Providers.HavsgrenLines;

public static class HavsgrenLinesServiceCodes
{
    // From the Havsgren Lines integration spec: docs/providers/havsgren-lines.md
    public static IReadOnlyList<ServiceOption> All { get; } =
    [
        new("FJF-ECO", "Havsgren Economy", ServiceLevel.Economy, TransitDays: 5),
        new("FJF-STD", "Havsgren Standard", ServiceLevel.Standard, TransitDays: 3),
        new("FJF-NXT", "Havsgren Next Day", ServiceLevel.Express, TransitDays: 1),
    ];
}
