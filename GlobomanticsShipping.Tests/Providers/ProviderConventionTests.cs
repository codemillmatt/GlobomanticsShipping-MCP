using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;
using GlobomanticsShipping.Tests.Support;

namespace GlobomanticsShipping.Tests.Providers;

/// <summary>
/// Rules every supported provider in the operations database must follow.
/// </summary>
public class ProviderConventionTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private IReadOnlyList<Provider> AllProviders => _database.CreateProviders().All;

    public void Dispose() => _database.Dispose();

    public static TheoryData<string> ProviderIds()
    {
        var ids = new TheoryData<string>();
        using var database = new TestDatabase();
        foreach (var provider in database.CreateProviders().All)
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
    public void OnlySupportedProvidersAreListed()
    {
        var supportedIds = new[] { "harbor-post", "greyvall-couriers", "havsgren-lines" };

        Assert.All(AllProviders, provider => Assert.Contains(provider.ProviderId, supportedIds, StringComparer.OrdinalIgnoreCase));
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

    private Provider Find(string providerId) => AllProviders.Single(p => p.ProviderId == providerId);
}
