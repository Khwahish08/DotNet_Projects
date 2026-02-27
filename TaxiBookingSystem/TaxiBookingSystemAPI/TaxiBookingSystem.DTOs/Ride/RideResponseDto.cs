namespace TaxiBookingSystem.DTOs.Ride
{
    public class RideResponseDto
    {
        public Guid RideId { get; set; }
        public string PickupLocation { get; set; }
        public string DropLocation { get; set; }
        public decimal EstimatedFare { get; set; }
        public string Status { get; set; }
        public string Pin { get; set; }
    }
}
