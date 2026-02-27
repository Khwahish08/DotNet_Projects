namespace TaxiBookingSystem.Models.Entities
{
    public class CancellationReason : BaseEntity
    {
        public string ReasonText { get; set; }
        public ICollection<Ride> Rides { get; set; } = new List<Ride>();
    }
}
