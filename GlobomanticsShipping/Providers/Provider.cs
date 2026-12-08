using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Providers;

/// <summary>
/// A delivery provider with its services and tracking codes, as stored in the operations database.
/// </summary>
public sealed class Provider(
    string providerId,
    string displayName,
    IReadOnlyList<ServiceOption> services,
    IReadOnlyDictionary<string, ShipmentStatus> trackingStatuses)
{
    /// <summary>Stable id used in URLs and stored on shipments, for example "harbor-post".</summary>
    public string ProviderId { get; } = providerId;

    public string DisplayName { get; } = displayName;

    /// <summary>The services we can book with this provider.</summary>
    public IReadOnlyList<ServiceOption> Services { get; } = services;

    /// <summary>The provider's tracking codes and the Globomantics Shipping status each one means.</summary>
    public IReadOnlyDictionary<string, ShipmentStatus> TrackingStatuses { get; } = trackingStatuses;

    public ServiceOption? FindService(string serviceCode) =>
        Services.FirstOrDefault(s => string.Equals(s.Code, serviceCode, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Returns the Globomantics Shipping status for a provider tracking code, or
    /// <see cref="ShipmentStatus.Unknown"/> when the code isn't mapped yet.
    /// </summary>
    public ShipmentStatus ToShipmentStatus(string statusCode) =>
        TrackingStatuses.GetValueOrDefault(statusCode, ShipmentStatus.Unknown);

    public bool IsOnboarding() => Services.Count == 0 || TrackingStatuses.Count == 0;
}

/// <summary>A service a provider offers, with its code exactly as the provider spells it.</summary>
public sealed record ServiceOption(string Code, string Name, ServiceLevel Level, int TransitDays);
