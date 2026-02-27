using System.ComponentModel.DataAnnotations.Schema;

namespace TaxiBookingSystem.Models.Entities
{
    public class Ride : BaseEntity
    {
        public Guid PassengerId { get; set; }

        [ForeignKey(nameof(PassengerId))]
        public User Passenger { get; set; } = default!;

        public Guid? DriverId { get; set; }

        [ForeignKey(nameof(DriverId))]
        public Driver? Driver { get; set; }

        public Guid VehicleTypeId { get; set; }

        [ForeignKey(nameof(VehicleTypeId))]
        public VehicleType VehicleType { get; set; } = default!;

        public string PickupLocation { get; set; }
        public string DropLocation { get; set; }

        public decimal PickupLatitude { get; set; }
        public decimal PickupLongitude { get; set; }

        public decimal DropLatitude { get; set; }
        public decimal DropLongitude { get; set; }

        public decimal EstimatedDistanceKm { get; set; }
        public int EstimatedDurationMinutes { get; set; }

        public decimal EstimatedFare { get; set; }
        
        public string? Pin { get; set; }

        public bool IsPaid { get; set; }

        public Guid RideStatusId { get; set; }

        [ForeignKey(nameof(RideStatusId))]
        public RideStatus RideStatus { get; set; } = default!;

        public Guid? CancellationReasonId { get; set; }

        [ForeignKey(nameof(CancellationReasonId))]
        public CancellationReason? CancellationReason { get; set; }

        public decimal? CancellationFee { get; set; }

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? AcceptedAt { get; set; }
        public DateTime? StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime? CancelledAt { get; set; }

        public ICollection<RideRequest> RideRequests { get; set; } = new List<RideRequest>();
    }


}
