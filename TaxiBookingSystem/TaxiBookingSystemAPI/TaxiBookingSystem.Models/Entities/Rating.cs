using System.ComponentModel.DataAnnotations.Schema;

namespace TaxiBookingSystem.Models.Entities
{
    public class Rating : BaseEntity
    {
        public Guid RideId { get; set; }

        [ForeignKey(nameof(RideId))]
        public Ride Ride { get; set; } = default!;

        public Guid GivenByUserId { get; set; }

        [ForeignKey(nameof(GivenByUserId))]
        public User GivenByUser { get; set; } = default!;

        public Guid GivenToUserId { get; set; }

        [ForeignKey(nameof(GivenToUserId))]
        public User GivenToUser { get; set; } = default!;

        public int Score { get; set; }
        public string? Comment { get; set; }
    }


}
