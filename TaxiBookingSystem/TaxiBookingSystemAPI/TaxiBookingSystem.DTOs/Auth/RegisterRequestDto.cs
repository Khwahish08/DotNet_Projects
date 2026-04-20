using System.ComponentModel.DataAnnotations;

namespace TaxiBookingSystem.DTOs.Auth
{
    public class RegisterRequestDto
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Full name must be between 2 and 100 characters.")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Full name can contain only letters and spaces.")]
        public string FullName { get; set; } = default!;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Invalid email format. Example: user@example.com")]
        [StringLength(150)]
        public string Email { get; set; } = default!;


        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
        [MaxLength(100)]
        public string Password { get; set; } = default!;


        [Required(ErrorMessage = "Phone number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [RegularExpression(@"^\+?[1-9]\d{9,14}$", ErrorMessage = "Phone number must be valid and include country code (e.g., +919876543210).")]
        public string PhoneNumber { get; set; } = default!;

        [Required(ErrorMessage = "Role is required.")]
        [RegularExpression("^(Driver|Passenger)$", ErrorMessage = "Role must be Driver, or Passenger.")]
        public string Role { get; set; }
    }
}
