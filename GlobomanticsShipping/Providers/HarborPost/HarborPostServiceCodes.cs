using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Providers.HarborPost;

public static class HarborPostServiceCodes
{
    public static IReadOnlyList<ServiceOption> All { get; } =
    [
        new("HP-ECO", "Harbor Economy", ServiceLevel.Economy, TransitDays: 4),
        new("HP-PRI", "Harbor Priority", ServiceLevel.Standard, TransitDays: 2),
        new("HP-EXP", "Harbor Express", ServiceLevel.Express, TransitDays: 1),
    ];
}
