using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Providers.FjordFreight;

public static class FjordFreightTrackingStatuses
{
    // Fjord Freight is still being onboarded. Its tracking codes are defined in the
    // Fjord Freight integration spec in the provider catalog.
    public static IReadOnlyDictionary<string, ShipmentStatus> All { get; } =
        new Dictionary<string, ShipmentStatus>(StringComparer.OrdinalIgnoreCase);
}
