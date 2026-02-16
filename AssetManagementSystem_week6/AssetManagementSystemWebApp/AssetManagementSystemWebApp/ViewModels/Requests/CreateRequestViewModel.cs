using System.ComponentModel.DataAnnotations;

namespace AssetManagementSystemWebApp.ViewModels.Requests
{
    public class CreateRequestViewModel
    {
        [Required]
        public string AssetCode { get; set; } = null!;
    }
}
