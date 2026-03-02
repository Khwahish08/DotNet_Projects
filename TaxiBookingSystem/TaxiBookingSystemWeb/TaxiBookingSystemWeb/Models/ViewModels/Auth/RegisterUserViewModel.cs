using System.ComponentModel.DataAnnotations;

namespace TaxiBookingSystemWeb.Models.ViewModels.Auth
{
    public class RegisterUserViewModel
    {
        [Required]
        public string FullName { get; set; } = default!;

        [Required]
        public string Email { get; set; } = default!;

        [Required]
        public string PhoneNumber { get; set; } = default!;

        [Required]
        public string Password { get; set; } = default!;

        [Required]
        public string ConfirmPassword { get; set; } = default!;
    }
}
