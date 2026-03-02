namespace TaxiBookingSystemWeb.Models.ApiModels.Ride
{
    public class RideDetailsApiModel
    {
        public Guid RideId { get; set; }
        public string Status { get; set; }

        public string PickupLocation { get; set; }
        public string DropLocation { get; set; }

        public decimal EstimatedFare { get; set; }

        public string? DriverName { get; set; }
        public string? DriverPhone { get; set; }

        public string? VehicleModel { get; set; }
        public string? VehicleColor { get; set; }
        public string? VehicleNumber { get; set; }

        public string? PassengerName { get; set; }
        public string? PassengerPhone { get; set; }

        public string? Pin { get; set; }

        public bool IsPaid { get; set; }
    }
}
