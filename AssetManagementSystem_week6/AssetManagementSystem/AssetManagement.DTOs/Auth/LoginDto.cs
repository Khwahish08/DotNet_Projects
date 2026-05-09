using System.ComponentModel.DataAnnotations;

namespace AssetManagement.DTOs.Auth
{
    public class LoginDto
    {
        [Required, EmailAddress]
        public string Email { get; set; }


        [Required]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Name must be between 4 and 50 characters")]
        public string Password { get; set; }
    }
}
