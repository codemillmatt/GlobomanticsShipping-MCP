using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;
using GlobomanticsShipping.Tests.Support;

namespace GlobomanticsShipping.Tests.Providers;

public class HavsgrenLinesServiceCodesTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private Provider _provider => _database.Provider("havsgren-lines");
    public void Dispose() => _database.Dispose();

    [Theory]
    [InlineData("HL-ECO", "Havsgren Economy", ServiceLevel.Economy, 5)]
    [InlineData("HL-STD", "Havsgren Standard", ServiceLevel.Standard, 3)]
    [InlineData("HL-NXT", "Havsgren Next Day", ServiceLevel.Express, 1)]
    public void MapsServiceCode(string code, string name, ServiceLevel level, int transitDays)
    {
        var service = _provider.FindService(code);

        Assert.Equal(new ServiceOption(code, name, level, transitDays), service);
    }

    [Fact]
    public void OffersOnlyTheServicesInTheSpec()
    {
        Assert.Equal(["HL-ECO", "HL-STD", "HL-NXT"], _provider.Services.Select(s => s.Code));
    }
}
