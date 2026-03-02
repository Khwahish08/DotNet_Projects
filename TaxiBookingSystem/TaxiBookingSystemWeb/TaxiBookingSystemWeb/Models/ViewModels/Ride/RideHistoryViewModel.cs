namespace TaxiBookingSystemWeb.Models.ViewModels.Ride
{
    public class RideHistoryViewModel
    {
        public Guid RideId { get; set; }
        public string PickupLocation { get; set; } = default!;
        public string DropLocation { get; set; } = default!;
        public decimal EstimatedFare { get; set; }
        public string Status { get; set; } = default!;
        public string? DriverName { get; set; }
        public string? PassengerName { get; set; }
        public string? VehicleNumber { get; set; }
    }
}
