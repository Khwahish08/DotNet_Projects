using System.ComponentModel.DataAnnotations;

namespace ECommerceCompanyDataAccessLayer.Models
{
    public class User
    {
        [Key] 
        [Required]
        [StringLength(50)]
        [RegularExpression(@"^[A-Za-z0-9._-]+$",
            ErrorMessage = "UserId can contain only letters, numbers, . - _")]
        public string Userid { get; set; }

        [Required]
        [StringLength(50)]
        public string Password { get; set; }

        [Required]
        [StringLength(50)]
        public string Role { get; set; }
    }
}
