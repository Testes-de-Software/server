using Bit.Core.Billing.Organizations;
using Xunit;

namespace Bit.Core.Test.Billing.Organizations;

public class OrganizationSeatCalculatorTests
{
    [Fact]
    public void GetAvailableSeats_LimitedPlanWithRoom_ReturnsDifference()
    {
        var available = OrganizationSeatCalculator.GetAvailableSeats(seatLimit: 10, occupiedSeats: 3);

        Assert.Equal(7, available);
    }

    [Fact]
    public void GetAvailableSeats_UnlimitedPlan_ReturnsNull()
    {
        var available = OrganizationSeatCalculator.GetAvailableSeats(seatLimit: null, occupiedSeats: 3);

        Assert.Null(available);
    }

    [Fact]
    public void GetAvailableSeats_OccupiedExceedsLimit_ReturnsZeroNotNegative()
    {
        var available = OrganizationSeatCalculator.GetAvailableSeats(seatLimit: 5, occupiedSeats: 8);

        Assert.Equal(0, available);
    }

    [Fact]
    public void GetAvailableSeats_OccupiedEqualsLimit_ReturnsZero()
    {
        var available = OrganizationSeatCalculator.GetAvailableSeats(seatLimit: 8, occupiedSeats: 8);

        Assert.Equal(0, available);
    }
}
