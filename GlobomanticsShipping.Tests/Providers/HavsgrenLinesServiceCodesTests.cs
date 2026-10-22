using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Providers.HavsgrenLines;
using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Tests.Providers;

public class HavsgrenLinesServiceCodesTests
{
    private readonly HavsgrenLinesAdapter _adapter = new();

    [Theory]
    [InlineData("HL-ECO", "Havsgren Economy", ServiceLevel.Economy, 5)]
    [InlineData("HL-STD", "Havsgren Standard", ServiceLevel.Standard, 3)]
    [InlineData("HL-NXT", "Havsgren Next Day", ServiceLevel.Express, 1)]
    public void MapsServiceCode(string code, string name, ServiceLevel level, int transitDays)
    {
        var service = _adapter.FindService(code);

        Assert.Equal(new ServiceOption(code, name, level, transitDays), service);
    }

    [Fact]
    public void OffersOnlyTheServicesInTheSpec()
    {
        Assert.Equal(["HL-ECO", "HL-STD", "HL-NXT"], _adapter.Services.Select(s => s.Code));
    }
}
