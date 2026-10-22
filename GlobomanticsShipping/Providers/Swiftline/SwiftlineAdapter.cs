using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Providers.Swiftline;

public sealed class SwiftlineAdapter : IProviderAdapter
{
    public string ProviderId => "swiftline";
    public string DisplayName => "Swiftline Courier";
    public IReadOnlyList<ServiceOption> Services => SwiftlineServiceCodes.All;
    public IReadOnlyDictionary<string, ShipmentStatus> TrackingStatuses => SwiftlineTrackingStatuses.All;
}
