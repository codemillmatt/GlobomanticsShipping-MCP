using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Providers.Swiftline;
using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Tests.Providers;

public class SwiftlineServiceCodesTests
{
    private readonly SwiftlineAdapter _adapter = new();

    [Theory]
    [InlineData("SWL-2H", "Two-hour courier", ServiceLevel.SameDay, 0)]
    [InlineData("SWL-SD", "Same-day courier", ServiceLevel.SameDay, 0)]
    [InlineData("SWL-ND", "Next-day courier", ServiceLevel.Express, 1)]
    public void MapsServiceCode(string code, string name, ServiceLevel level, int transitDays)
    {
        var service = _adapter.FindService(code);

        Assert.Equal(new ServiceOption(code, name, level, transitDays), service);
    }

    [Fact]
    public void OffersOnlyTheServicesInTheSpec()
    {
        Assert.Equal(["SWL-2H", "SWL-SD", "SWL-ND"], _adapter.Services.Select(s => s.Code));
    }
}
