using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;
using GlobomanticsShipping.Tests.Support;

namespace GlobomanticsShipping.Tests.Providers;

public class HarborPostTrackingStatusesTests : IDisposable
{
    private readonly TestDatabase _database = new();
    private Provider _provider => _database.Provider("harbor-post");
    public void Dispose() => _database.Dispose();

    [Theory]
    [InlineData("PRE_ADVICE", ShipmentStatus.Booked)]
    [InlineData("ACCEPTED", ShipmentStatus.PickedUp)]
    [InlineData("IN_TRANSIT", ShipmentStatus.InTransit)]
    [InlineData("ARRIVED_AT_DEPOT", ShipmentStatus.InTransit)]
    [InlineData("OUT_FOR_DELIVERY", ShipmentStatus.OutForDelivery)]
    [InlineData("DELIVERED", ShipmentStatus.Delivered)]
    [InlineData("DELIVERED_TO_PICKUP_POINT", ShipmentStatus.Delivered)]
    [InlineData("NOT_DELIVERED", ShipmentStatus.DeliveryFailed)]
    [InlineData("HELD", ShipmentStatus.OnHold)]
    [InlineData("RETURNED", ShipmentStatus.Returned)]
    public void MapsTrackingCode(string code, ShipmentStatus expected)
    {
        Assert.Equal(expected, _provider.ToShipmentStatus(code));
    }

    [Fact]
    public void MapsEveryCodeInTheSpec()
    {
        Assert.Equal(10, _provider.TrackingStatuses.Count);
    }
}
