using System.ComponentModel.DataAnnotations.Schema;

namespace TaxiBookingSystem.Models.Entities
{
    public class RideRequest : BaseEntity
    {
        public Guid RideId { get; set; }

        [ForeignKey(nameof(RideId))]
        public Ride Ride { get; set; } = default!;

        public Guid DriverId { get; set; }

        [ForeignKey(nameof(DriverId))]
        public Driver Driver { get; set; } = default!;

        public Guid RideRequestStatusId { get; set; }

        [ForeignKey(nameof(RideRequestStatusId))]
        public RideRequestStatus RideRequestStatus { get; set; } = default!;

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? RespondedAt { get; set; }

        public int AttemptOrder { get; set; }
    }

}
