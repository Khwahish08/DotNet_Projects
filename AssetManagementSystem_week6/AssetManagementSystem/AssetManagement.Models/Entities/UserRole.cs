namespace AssetManagement.Models.Entities
{
    public class UserRole : BaseEntity
    {
        public int UserRoleId {  get; set; }
        public string RoleName { get; set; }

        public ICollection<User> Users { get; set; }

    }
}
