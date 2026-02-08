using AssetManagementSystemWebAPI.Enums;
using System.ComponentModel.DataAnnotations;

namespace AssetManagementSystemWebAPI.DTOs
{
    public class UpdateAssetDto
    {
        public string AssetCode { get; set; }
        public bool IsAssigned { get; set; }
        public AssetType AssetType { get; set; }
    }

}
