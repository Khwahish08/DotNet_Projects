namespace TaxiBookingSystemWeb.Models.ApiModels.Driver
{
    public class VehicleRegistrationApiModel
    {
        public string LicenseNumber { get; set; } = default!;
        public string VehicleNumber { get; set; } = default!;
        public Guid VehicleTypeId { get; set; }
        public string Color { get; set; } = default!;
        public string Model { get; set; } = default!;
    }
}
