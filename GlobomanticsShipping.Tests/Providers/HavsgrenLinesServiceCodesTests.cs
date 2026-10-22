using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Providers.HavsgrenLines;
using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Tests.Providers;

public class HavsgrenLinesServiceCodesTests
{
    private readonly HavsgrenLinesAdapter _adapter = new();

    [Theory]
    [InlineData("FJF-ECO", "Havsgren Economy", ServiceLevel.Economy, 5)]
    [InlineData("FJF-STD", "Havsgren Standard", ServiceLevel.Standard, 3)]
    [InlineData("FJF-NXT", "Havsgren Next Day", ServiceLevel.Express, 1)]
    public void MapsServiceCode(string code, string name, ServiceLevel level, int transitDays)
    {
        var service = _adapter.FindService(code);

        Assert.Equal(new ServiceOption(code, name, level, transitDays), service);
    }

    [Fact]
    public void OffersOnlyTheServicesInTheSpec()
    {
        Assert.Equal(["FJF-ECO", "FJF-STD", "FJF-NXT"], _adapter.Services.Select(s => s.Code));
    }
}
