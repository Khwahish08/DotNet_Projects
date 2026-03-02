namespace TaxiBookingSystemWeb.Models.ApiModels.Ride
{
    public class EstimateFareApiModel
    {
        public decimal PickupLatitude { get; set; }
        public decimal PickupLongitude { get; set; }
        public decimal DropLatitude { get; set; }
        public decimal DropLongitude { get; set; }
    }
}
