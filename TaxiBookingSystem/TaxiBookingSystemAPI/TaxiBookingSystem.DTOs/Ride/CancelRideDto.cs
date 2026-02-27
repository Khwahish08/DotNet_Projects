namespace TaxiBookingSystem.DTOs.Ride
{
    public class CancelRideDto
    {
        public Guid RideId { get; set; }
        public Guid CancellationReasonId { get; set; }
    }
}
