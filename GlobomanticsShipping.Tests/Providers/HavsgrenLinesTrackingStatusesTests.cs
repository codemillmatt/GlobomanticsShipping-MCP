using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;
using GlobomanticsShipping.Tests.Support;

namespace GlobomanticsShipping.Tests.Providers;

public class HavsgrenLinesTrackingStatusesTests
{
    private readonly Provider _provider = TestDatabase.Shared.Provider("havsgren-lines");

    [Theory]
    [InlineData("MANIFESTED", ShipmentStatus.Booked)]
    [InlineData("COLLECTED", ShipmentStatus.PickedUp)]
    [InlineData("AT_HUB", ShipmentStatus.InTransit)]
    [InlineData("IN_LINEHAUL", ShipmentStatus.InTransit)]
    [InlineData("WITH_COURIER", ShipmentStatus.OutForDelivery)]
    [InlineData("DELIVERED_NEIGHBOUR", ShipmentStatus.Delivered)]
    [InlineData("ATTEMPT_FAILED", ShipmentStatus.DeliveryFailed)]
    [InlineData("IN_LOCKER", ShipmentStatus.OnHold)]
    [InlineData("ADDRESS_QUERY", ShipmentStatus.OnHold)]
    public void MapsTrackingCode(string code, ShipmentStatus expected)
    {
        Assert.Equal(expected, _provider.ToShipmentStatus(code));
    }

    [Fact]
    public void MapsEveryCodeInTheSpec()
    {
        Assert.Equal(9, _provider.TrackingStatuses.Count);
    }
}
