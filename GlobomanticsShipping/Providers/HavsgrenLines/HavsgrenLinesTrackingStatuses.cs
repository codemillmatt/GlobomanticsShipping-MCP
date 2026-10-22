using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Providers.HavsgrenLines;

public static class HavsgrenLinesTrackingStatuses
{
    // From the Havsgren Lines integration spec: docs/providers/havsgren-lines.md
    public static IReadOnlyDictionary<string, ShipmentStatus> All { get; } =
        new Dictionary<string, ShipmentStatus>(StringComparer.OrdinalIgnoreCase)
        {
            ["MANIFESTED"] = ShipmentStatus.Booked,
            ["COLLECTED"] = ShipmentStatus.PickedUp,
            ["AT_HUB"] = ShipmentStatus.InTransit,
            ["IN_LINEHAUL"] = ShipmentStatus.InTransit,
            ["WITH_COURIER"] = ShipmentStatus.OutForDelivery,
            ["DELIVERED_NEIGHBOUR"] = ShipmentStatus.Delivered,
            ["ATTEMPT_FAILED"] = ShipmentStatus.DeliveryFailed,
            ["IN_LOCKER"] = ShipmentStatus.OnHold,
            ["ADDRESS_QUERY"] = ShipmentStatus.OnHold,
        };
}
