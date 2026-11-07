using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;
using GlobomanticsShipping.Tests.Support;

namespace GlobomanticsShipping.Tests.Providers;

/// <summary>
/// Rules every provider in the operations database must follow. New providers are picked up automatically.
/// </summary>
public class ProviderConventionTests
{
    private static readonly IReadOnlyList<Provider> AllProviders = TestDatabase.Shared.CreateProviders().All;

    public static TheoryData<string> ProviderIds()
    {
        var ids = new TheoryData<string>();
        foreach (var provider in AllProviders)
        {
            ids.Add(provider.ProviderId);
        }

        return ids;
    }

    [Fact]
    public void ProviderIdsAreUnique()
    {
        var ids = AllProviders.Select(p => p.ProviderId).ToList();

        Assert.Equal(ids.Count, ids.Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Fact]
    public void ServiceCodesAreUniqueAcrossProviders()
    {
        var codes = AllProviders.SelectMany(p => p.Services).Select(s => s.Code).ToList();

        Assert.Equal(codes.Count, codes.Distinct(StringComparer.OrdinalIgnoreCase).Count());
    }

    [Theory]
    [MemberData(nameof(ProviderIds))]
    public void TrackingCodesMatchRegardlessOfCase(string providerId)
    {
        var provider = Find(providerId);

        foreach (var (code, status) in provider.TrackingStatuses)
        {
            Assert.Equal(status, provider.ToShipmentStatus(code.ToLowerInvariant()));
        }
    }

    [Theory]
    [MemberData(nameof(ProviderIds))]
    public void UnrecognisedTrackingCodeIsUnknown(string providerId)
    {
        Assert.Equal(ShipmentStatus.Unknown, Find(providerId).ToShipmentStatus("NOT_A_REAL_CODE"));
    }

    [Theory]
    [MemberData(nameof(ProviderIds))]
    public void NoTrackingCodeMapsToUnknown(string providerId)
    {
        Assert.DoesNotContain(ShipmentStatus.Unknown, Find(providerId).TrackingStatuses.Values);
    }

    private static Provider Find(string providerId) => AllProviders.Single(p => p.ProviderId == providerId);
}
