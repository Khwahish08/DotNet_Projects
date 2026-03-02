namespace TaxiBookingSystemWeb.Models.ApiModels.Ride
{
    public class RideResponseApiModel
    {
        public Guid RideId { get; set; }
        public string PickupLocation { get; set; }
        public string DropLocation { get; set; }
        public decimal EstimatedFare { get; set; }
        public string RideRequestStatus { get; set; }
        public string Pin { get; set; }
    }
}
