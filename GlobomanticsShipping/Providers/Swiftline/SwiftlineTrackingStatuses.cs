using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Providers.Swiftline;

public static class SwiftlineTrackingStatuses
{
    public static IReadOnlyDictionary<string, ShipmentStatus> All { get; } =
        new Dictionary<string, ShipmentStatus>(StringComparer.OrdinalIgnoreCase)
        {
            ["CRT"] = ShipmentStatus.Booked,
            ["PKU"] = ShipmentStatus.PickedUp,
            ["ENR"] = ShipmentStatus.InTransit,
            ["OFD"] = ShipmentStatus.OutForDelivery,
            ["DLV"] = ShipmentStatus.Delivered,
            ["ATT"] = ShipmentStatus.DeliveryFailed,
            ["HLD"] = ShipmentStatus.OnHold,
            ["RTS"] = ShipmentStatus.Returned,
        };
}
