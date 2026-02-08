using System.ComponentModel.DataAnnotations;
using AssetManagementSystemWebAPI.Enums;

namespace AssetManagementSystemWebAPI.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Name must be between 6 and 50 characters")]
        public string Password {  get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [EmailAddress]
        public string? Email { get; set; }

        public UserRole Role { get; set; }

        public ICollection<Asset> Assets { get; set; }
    }

}
