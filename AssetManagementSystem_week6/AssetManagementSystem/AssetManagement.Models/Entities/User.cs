using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagement.Models.Entities
{
    public class User : BaseEntity
    {
        [Key]
        public int UserId { get; set; }

        public string Password { get; set; }

        public string FullName { get; set; }

        public string? Email { get; set; }

        [ForeignKey("UserRole")]
        public int UserRoleId { get; set; }

        public UserRole UserRole { get; set; }

        public ICollection<AssetRequest> AssetRequests { get; set; }
    }
}

