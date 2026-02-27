using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaxiBookingSystem.Models.Entities
{
    public class Driver : BaseEntity
    {
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = default!;

        public decimal AverageRating { get; set; } = 0;
        public int TotalRatings { get; set; } = 0;

        public bool IsOnline { get; set; }
        public bool IsAvailable { get; set; }

        public string LicenseNumber { get; set; } = default!;
        public bool IsApproved { get; set; } = false;

        public Guid? CurrentRideId { get; set; }

        [ForeignKey(nameof(CurrentRideId))]
        public Ride? CurrentRide { get; set; }

        public DriverVehicle? DriverVehicle { get; set; }

        public decimal? CurrentLatitude { get; set; }
        public decimal? CurrentLongitude { get; set; }
        public DateTime? LocationLastUpdated { get; set; }

        [Timestamp]
        public byte[] RowVersion { get; set; } = default!;

        public ICollection<Ride> Rides { get; set; } = new List<Ride>();
    }


}
