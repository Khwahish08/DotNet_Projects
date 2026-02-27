namespace TaxiBookingSystem.DTOs.Ride
{
    public class CancellationReasonDto
    {
        public Guid Id { get; set; }

        public string ReasonText { get; set; } = string.Empty;
    }
}
