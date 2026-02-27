namespace TaxiBookingSystem.DTOs.Ride
{
    public class EstimateFareResponseDto
    {
        public Guid VehicleTypeId { get; set; }
        public string VehicleTypeName { get; set; }
        public decimal EstimatedFare { get; set; }
        public decimal EstimatedDistanceKm { get; set; }
    }
}
