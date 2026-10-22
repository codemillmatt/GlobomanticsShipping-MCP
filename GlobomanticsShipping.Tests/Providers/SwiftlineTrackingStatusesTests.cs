using GlobomanticsShipping.Providers;
using GlobomanticsShipping.Providers.Swiftline;
using GlobomanticsShipping.Shipments;

namespace GlobomanticsShipping.Tests.Providers;

public class SwiftlineTrackingStatusesTests
{
    private readonly SwiftlineAdapter _adapter = new();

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
        Assert.Equal(expected, _adapter.ToShipmentStatus(code));
    }

    [Fact]
    public void MapsEveryCodeInTheSpec()
    {
        Assert.Equal(8, _adapter.TrackingStatuses.Count);
    }
}
