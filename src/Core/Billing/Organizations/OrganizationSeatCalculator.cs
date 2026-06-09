namespace Bit.Core.Billing.Organizations;

public static class OrganizationSeatCalculator
{
    public static int? GetAvailableSeats(int? seatLimit, int occupiedSeats) =>
        seatLimit.HasValue ? Math.Max(0, seatLimit.Value - occupiedSeats) : null;
}
