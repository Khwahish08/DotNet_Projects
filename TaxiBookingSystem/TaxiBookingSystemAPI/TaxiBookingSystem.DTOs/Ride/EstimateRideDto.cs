namespace TaxiBookingSystem.DTOs.Ride
{
    public class EstimateRideDto
    {
        public decimal PickupLatitude { get; set; }
        public decimal PickupLongitude { get; set; }
        public decimal DropLatitude { get; set; }
        public decimal DropLongitude { get; set; }
    }
}
