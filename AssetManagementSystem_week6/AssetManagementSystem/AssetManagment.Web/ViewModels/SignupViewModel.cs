using System.ComponentModel.DataAnnotations;

namespace AssetManagment.Web.ViewModels
{
    public class SignupViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email")]
        public string Email { get; set; }

        [Required, MinLength(6)]
        public string Password { get; set; }

        [Required, MaxLength(50)]
        public string FullName { get; set; }
    }

}
