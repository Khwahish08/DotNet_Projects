using System.ComponentModel.DataAnnotations;

namespace TaxiBookingSystem.DTOs.Driver
{
    public class RegisterDriverDto
    {
        [Required(ErrorMessage = "License number is required.")]
        [StringLength(20, MinimumLength = 5, ErrorMessage = "License number must be between 5 and 20 characters.")]
        [RegularExpression(@"^[A-Z0-9]+$", ErrorMessage = "License number can contain only uppercase letters and numbers.")]
        public string LicenseNumber { get; set; } = default!;

        [Required(ErrorMessage = "Vehicle number is required.")]
        [RegularExpression(@"^[A-Z]{2}[0-9]{2}[A-Z]{2}[0-9]{4}$", ErrorMessage = "Vehicle number must follow format: MH12AB1234.")]
        public string VehicleNumber { get; set; } = default!;

        [Required(ErrorMessage = "Vehicle model is required.")]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Vehicle model must be between 2 and 50 characters.")]
        public string VehicleModel { get; set; } = default!;

        [Required(ErrorMessage = "Vehicle color is required.")]
        [StringLength(30)]
        [RegularExpression(@"^[A-Za-z\s]+$",
            ErrorMessage = "Color can contain only letters and spaces.")]
        public string Color { get; set; } = default!;

        [Required(ErrorMessage = "Vehicle type Id is required.")]
        public string VehicleTypeId { get; set; } = default!;
    }
}
