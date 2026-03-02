namespace TaxiBookingSystemWeb.Models.ApiModels.Ride
{
    public class CancelRideApiModel
    {
        public Guid RideId { get; set; }
        public Guid CancellationReasonId { get; set; }
    }
}
