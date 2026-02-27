namespace TaxiBookingSystem.DTOs.Ride
{
    public class StartRideDto
    {
        public Guid RideId { get; set; }
        public string Pin { get; set; } = default!;
    }
}
