using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Providers.FjordFreight;

public static class FjordFreightServiceCodes
{
    // Fjord Freight is still being onboarded. Its service codes are defined in the
    // Fjord Freight integration spec in the provider catalog.
    public static IReadOnlyList<ServiceOption> All { get; } = [];
}
