namespace TaxiBookingSystemWeb.Models.ViewModels.Ride
{
    public class ActiveRideViewModel
    {
        public Guid RideId { get; set; }
        public string PickupLocation { get; set; }
        public string DropLocation { get; set; }
        public string PassengerName { get; set; }
        public decimal Fare { get; set; }

        public string Status { get; set; }

        public string EnteredPin { get; set; }

        public bool IsStarted { get; set; }
        public bool IsCompleted { get; set; }
        public bool IsPaid { get; set; }
    }
}
