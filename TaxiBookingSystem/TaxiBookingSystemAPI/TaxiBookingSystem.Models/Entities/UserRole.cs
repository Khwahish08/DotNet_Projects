namespace TaxiBookingSystem.Models.Entities
{
    public class UserRole : BaseEntity
    {
        public string UserRoleName { get; set; }
        public ICollection<User> Users { get; set; }
    }
}
