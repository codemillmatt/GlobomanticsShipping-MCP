using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Shipments;
using GlobomanticsShipping.Tests.Support;

namespace GlobomanticsShipping.Tests.Providers;

public class SwiftlineTrackingStatusesTests
{
    private readonly Provider _provider = TestDatabase.Shared.Provider("swiftline");

    [Theory]
    [InlineData("CRT", ShipmentStatus.Booked)]
    [InlineData("PKU", ShipmentStatus.PickedUp)]
    [InlineData("ENR", ShipmentStatus.InTransit)]
    [InlineData("OFD", ShipmentStatus.OutForDelivery)]
    [InlineData("DLV", ShipmentStatus.Delivered)]
    [InlineData("ATT", ShipmentStatus.DeliveryFailed)]
    [InlineData("HLD", ShipmentStatus.OnHold)]
    [InlineData("RTS", ShipmentStatus.Returned)]
    public void MapsTrackingCode(string code, ShipmentStatus expected)
    {
        Assert.Equal(expected, _provider.ToShipmentStatus(code));
    }

    [Fact]
    public void MapsEveryCodeInTheSpec()
    {
        Assert.Equal(8, _provider.TrackingStatuses.Count);
    }
}
