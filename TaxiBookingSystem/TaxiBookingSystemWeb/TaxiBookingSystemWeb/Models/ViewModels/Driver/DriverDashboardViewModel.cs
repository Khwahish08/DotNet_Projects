namespace TaxiBookingSystemWeb.Models.ViewModels.Driver
{
    public class DriverDashboardViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public bool IsOnline { get; set; }
        public bool IsAvailable { get; set; }
        public bool IsApproved { get; set; }
    }
}
