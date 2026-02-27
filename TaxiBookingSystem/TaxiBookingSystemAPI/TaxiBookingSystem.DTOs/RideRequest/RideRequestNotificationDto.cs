namespace TaxiBookingSystem.DTOs.RideRequest
{
    public class RideRequestNotificationDto
    {
        public Guid RideRequestId { get; set; }
        public Guid RideId { get; set; }
        public string Pickup { get; set; }
        public string Drop { get; set; }
        public string PassengerName { get; set; }
        public decimal EstimatedFare { get; set; }
        public decimal EstimatedDistanceKm { get; set; }
        public int EstimatedDurationMinutes { get; set; }
    }
}
