using System.ComponentModel.DataAnnotations.Schema;

namespace TaxiBookingSystem.Models.Entities
{
    public class User : BaseEntity
    {
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string? PhoneNumber { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;

        public Guid UserRoleId { get; set; }

        [ForeignKey(nameof(UserRoleId))]
        public UserRole UserRole { get; set; }

        public Driver? DriverProfile { get; set; }

        public ICollection<Ride> PassengerRides { get; set; } = new List<Ride>();
    }


}
