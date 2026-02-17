using System.ComponentModel.DataAnnotations;

namespace AssetManagementSystemWebApp.ViewModels.Auth
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage ="This field is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name should be in the range of 2-50 characters")]
        [RegularExpression(@"^[a-zA-Z ]+$", ErrorMessage = "Only letters are allowed")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "This field is required")]
        [EmailAddress]
        public string Email { get; set; }

        [Required(ErrorMessage = "This field is required")]
        [StringLength(20, MinimumLength = 6, ErrorMessage = "Password should be in the range of 6-20 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "This field is required")]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
