using System.ComponentModel.DataAnnotations;

namespace TaxiBookingSystemWeb.Models.ApiModels.Ride
{
    public class CreateRideApiModel
    {
        public string PickupLocation { get; set; } = default!;
        public string DropLocation { get; set; } = default!;
        public decimal PickupLatitude { get; set; }
        public decimal PickupLongitude { get; set; }
        public decimal DropLatitude { get; set; }
        public decimal DropLongitude { get; set; }
        public Guid VehicleTypeId { get; set; } = default!;
    }
}
