using System.ComponentModel.DataAnnotations;

namespace AssetManagment.Web.ViewModels
{
    public class SignupViewModel
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, MinLength(6)]
        public string Password { get; set; }

        [Required, MaxLength(50)]
        public string FullName { get; set; }
    }

}
