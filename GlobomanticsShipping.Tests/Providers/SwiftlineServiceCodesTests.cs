using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;
using GlobomanticsShipping.Tests.Support;

namespace GlobomanticsShipping.Tests.Providers;

public class SwiftlineServiceCodesTests
{
    private readonly Provider _provider = TestDatabase.Shared.Provider("swiftline");

    [Theory]
    [InlineData("GC-2H", "Two-hour courier", ServiceLevel.SameDay, 0)]
    [InlineData("GC-SD", "Same-day courier", ServiceLevel.SameDay, 0)]
    [InlineData("GC-ND", "Next-day courier", ServiceLevel.Express, 1)]
    public void MapsServiceCode(string code, string name, ServiceLevel level, int transitDays)
    {
        var service = _provider.FindService(code);

        Assert.Equal(new ServiceOption(code, name, level, transitDays), service);
    }

    [Fact]
    public void OffersOnlyTheServicesInTheSpec()
    {
        Assert.Equal(["GC-2H", "GC-SD", "GC-ND"], _provider.Services.Select(s => s.Code));
    }
}
