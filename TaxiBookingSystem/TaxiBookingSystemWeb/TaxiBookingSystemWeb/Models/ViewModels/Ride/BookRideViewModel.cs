using TaxiBookingSystemWeb.Models.ApiModels.Ride;

namespace TaxiBookingSystemWeb.Models.ViewModels.Ride
{
    public class BookRideViewModel
    {
        public string PickupLocation { get; set; } = default!;
        public string DropLocation { get; set; } = default!;

        public decimal PickupLatitude { get; set; }
        public decimal PickupLongitude { get; set; }

        public decimal DropLatitude { get; set; }
        public decimal DropLongitude { get; set; }

        public List<EstimateFareResponseApiModel>? Estimates { get; set; }
    }
}
