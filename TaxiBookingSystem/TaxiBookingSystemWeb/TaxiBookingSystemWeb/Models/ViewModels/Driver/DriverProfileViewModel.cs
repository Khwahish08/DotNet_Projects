namespace TaxiBookingSystemWeb.Models.ViewModels.Driver
{
    public class DriverProfileViewModel
    {
        public Guid DriverId { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public decimal AverageRating { get; set; }
        public bool IsOnline { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsApproved { get; set; }
        public Guid? CurrentRideId { get; set; }
    }
}
