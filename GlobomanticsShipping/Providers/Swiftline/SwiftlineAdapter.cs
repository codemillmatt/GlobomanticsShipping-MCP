using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Providers.Swiftline;

public sealed class SwiftlineAdapter : IProviderAdapter
{
    public string ProviderId => "swiftline";
    public string DisplayName => "Greyvall Couriers";
    public IReadOnlyList<ServiceOption> Services => SwiftlineServiceCodes.All;
    public IReadOnlyDictionary<string, ShipmentStatus> TrackingStatuses => SwiftlineTrackingStatuses.All;
}
