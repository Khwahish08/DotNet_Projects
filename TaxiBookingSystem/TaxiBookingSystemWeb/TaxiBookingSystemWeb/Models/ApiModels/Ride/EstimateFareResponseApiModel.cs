namespace TaxiBookingSystemWeb.Models.ApiModels.Ride
{
    public class EstimateFareResponseApiModel
    {
        public Guid VehicleTypeId { get; set; }
        public string VehicleTypeName { get; set; } = default!;
        public decimal EstimatedFare { get; set; }
        public decimal EstimatedDistanceKm { get; set; }
    }
}
