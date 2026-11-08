using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;
using GlobomanticsShipping.Tests.Support;

namespace GlobomanticsShipping.Tests.Providers;

public class HarborPostServiceCodesTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private Provider _provider => _database.Provider("harbor-post");
    public void Dispose() => _database.Dispose();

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
