using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Providers.HarborPost;
using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Tests.Providers;

public class HarborPostServiceCodesTests
{
    private readonly HarborPostAdapter _adapter = new();

    [Theory]
    [InlineData("HP-ECO", "Harbor Economy", ServiceLevel.Economy, 4)]
    [InlineData("HP-PRI", "Harbor Priority", ServiceLevel.Standard, 2)]
    [InlineData("HP-EXP", "Harbor Express", ServiceLevel.Express, 1)]
    public void MapsServiceCode(string code, string name, ServiceLevel level, int transitDays)
    {
        var service = _adapter.FindService(code);

        Assert.Equal(new ServiceOption(code, name, level, transitDays), service);
    }

    [Fact]
    public void OffersOnlyTheServicesInTheSpec()
    {
        Assert.Equal(["HP-ECO", "HP-PRI", "HP-EXP"], _adapter.Services.Select(s => s.Code));
    }
}
