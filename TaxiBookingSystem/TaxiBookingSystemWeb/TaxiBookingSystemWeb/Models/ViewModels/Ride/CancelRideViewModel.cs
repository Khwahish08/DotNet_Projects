namespace TaxiBookingSystemWeb.Models.ViewModels.Ride
{
    public class CancelRideViewModel
    {
        public Guid RideId { get; set; }
        public Guid CancellationReasonId { get; set; }
    }
}
