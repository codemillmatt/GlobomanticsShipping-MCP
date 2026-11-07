using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;
using GlobomanticsShipping.Tests.Support;

namespace GlobomanticsShipping.Tests.Providers;

public class HarborPostServiceCodesTests
{
    private readonly Provider _provider = TestDatabase.Shared.Provider("harbor-post");

    [Theory]
    [InlineData("HP-ECO", "Harbor Economy", ServiceLevel.Economy, 4)]
    [InlineData("HP-PRI", "Harbor Priority", ServiceLevel.Standard, 2)]
    [InlineData("HP-EXP", "Harbor Express", ServiceLevel.Express, 1)]
    public void MapsServiceCode(string code, string name, ServiceLevel level, int transitDays)
    {
        var service = _provider.FindService(code);

        Assert.Equal(new ServiceOption(code, name, level, transitDays), service);
    }

    [Fact]
    public void OffersOnlyTheServicesInTheSpec()
    {
        Assert.Equal(["HP-ECO", "HP-PRI", "HP-EXP"], _provider.Services.Select(s => s.Code));
    }
}
