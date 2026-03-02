using TaxiBookingSystemWeb.Models.ApiModels.Ride;

namespace TaxiBookingSystemWeb.Models.ViewModels.Ride
{
    public class RideDetailsViewModel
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

        public List<CancellationReasonApiModel> CancellationReasons { get; set; }
        = new();

        public Guid SelectedReasonId { get; set; }
    }
}
