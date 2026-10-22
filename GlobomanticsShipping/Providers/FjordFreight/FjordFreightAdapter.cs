using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Providers.FjordFreight;

public sealed class FjordFreightAdapter : IProviderAdapter
{
    public string ProviderId => "fjord-freight";
    public string DisplayName => "Fjord Freight";
    public IReadOnlyList<ServiceOption> Services => FjordFreightServiceCodes.All;
    public IReadOnlyDictionary<string, ShipmentStatus> TrackingStatuses => FjordFreightTrackingStatuses.All;
}
