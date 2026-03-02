namespace TaxiBookingSystemWeb.Models.ApiModels.Driver
{
    public class DriverDetailsApiModel
    {
        public Guid DriverId { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string LicenseNumber { get; set; } = default!;
        public string VehicleNumber { get; set; } = default!;
        public string VehicleModel { get; set; } = default!;
        public string Color { get; set; } = default!;
    }
}
