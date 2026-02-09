using AssetManagement.Models.Enums;

namespace AssetManagment.Web.ViewModels
{
    public class AssetViewModel
    {
        public string AssetCode { get; set; }
        public AssetType AssetType { get; set; }
        public string Name { get; set; }
        public bool IsAssigned { get; set; }
        public string? AssignedToEmail { get; set; }
    }
}
