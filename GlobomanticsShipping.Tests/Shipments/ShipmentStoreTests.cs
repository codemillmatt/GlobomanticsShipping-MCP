using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Providers.HarborPost;
using GlobomanticsShipping.Providers.HavsgrenLines;
using GlobomanticsShipping.Providers.Swiftline;
using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Tests.Shipments;

public class ShipmentStoreTests
{
    private static readonly DateTimeOffset Now = new(2026, 10, 9, 12, 0, 0, TimeSpan.Zero);

    private readonly ShipmentStore _store = new(new FixedTimeProvider(Now));
    private readonly ProviderDirectory _providers = new([new HarborPostAdapter(), new SwiftlineAdapter(), new HavsgrenLinesAdapter()]);

    [Fact]
    public void BookingGivesTheShipmentTheNextReference()
    {
        var highest = _store.All().Max(s => s.Reference);

        var shipment = _store.Book("swiftline", "GC-ND", new("Ava Hall", "Example Street 100", "000 00", "Stockholm"), 1.5m);

        Assert.True(string.CompareOrdinal(shipment.Reference, highest) > 0);
        Assert.Equal("GBL-104214", shipment.Reference);
        Assert.Same(shipment, _store.Find(shipment.Reference));
    }

    [Fact]
    public void EverySampleShipmentUsesTheGblPrefix()
    {
        Assert.All(_store.All(), shipment => Assert.StartsWith("GBL-", shipment.Reference));
    }

    [Fact]
    public void ConsecutiveBookingsKeepUniqueGblReferences()
    {
        var first = _store.Book("harbor-post", "HP-ECO", new("Ava Hall", "Example Street 100", "000 00", "Stockholm"), 1m);
        var second = _store.Book("harbor-post", "HP-ECO", new("Ava Hall", "Example Street 101", "000 00", "Stockholm"), 1m);

        Assert.Equal("GBL-104214", first.Reference);
        Assert.Equal("GBL-104215", second.Reference);
        Assert.Same(first, _store.Find("gbl-104214"));
    }

    [Fact]
    public void NewlyBookedShipmentIsBooked()
    {
        var shipment = _store.Book("harbor-post", "HP-ECO", new("Ava Hall", "Example Street 101", "000 00", "Stockholm"), 2m);

        var overview = _providers.Describe(shipment);

        Assert.Equal(ShipmentStatus.Booked, overview.Status);
        Assert.Equal(Now, shipment.BookedAt);
    }

    [Fact]
    public void StatusComesFromTheLatestTrackingEvent()
    {
        var shipment = _store.Find("GBL-104201")!;

        Assert.Equal(ShipmentStatus.Delivered, _providers.Describe(shipment).Status);
    }

    [Fact]
    public void SampleShipmentWithoutTrackingEventsIsBooked()
    {
        var shipment = _store.Find("GBL-104212")!;
        var overview = _providers.Describe(shipment);

        Assert.Equal("GBL-104212", shipment.Reference);
        Assert.Equal("harbor-post", shipment.ProviderId);
        Assert.Equal("harbor-post", overview.Provider.ProviderId);
        Assert.Equal("HP-ECO", shipment.ServiceCode);
        Assert.Equal("HP-ECO", overview.Service?.Code);
        Assert.Equal(Now.AddHours(-2), shipment.BookedAt);
        Assert.Empty(shipment.Events);
        Assert.Equal(ShipmentStatus.Booked, overview.Status);
    }

    [Fact]
    public void SampleShipmentWithPreAdviceIsBooked()
    {
        var shipment = _store.Find("GBL-104213")!;
        var overview = _providers.Describe(shipment);

        Assert.Equal("GBL-104213", shipment.Reference);
        Assert.Equal("harbor-post", shipment.ProviderId);
        Assert.Equal("harbor-post", overview.Provider.ProviderId);
        Assert.Equal("HP-PRI", shipment.ServiceCode);
        Assert.Equal("HP-PRI", overview.Service?.Code);
        Assert.Equal(Now.AddHours(-4), shipment.BookedAt);
        Assert.Equal([new TrackingEvent(Now.AddHours(-3), "PRE_ADVICE", "Gothenburg")], shipment.Events);
        Assert.Equal(ShipmentStatus.Booked, overview.Status);
    }

    [Fact]
    public void EverySampleShipmentHasARegisteredProvider()
    {
        Assert.All(_store.All(), s => Assert.NotNull(_providers.Find(s.ProviderId)));
    }

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
