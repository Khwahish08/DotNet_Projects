using System.ComponentModel.DataAnnotations;
using AssetManagementSystemWebAPI.Enums;

namespace AssetManagementSystemWebAPI.Models
{
    public class Asset
    {
        [Key]
        public int AssetId {  get; set; }

        [Required]
        [StringLength(20)]
        public string AssetCode { get; set; }

        [Required]
        [EnumDataType(typeof(AssetType), ErrorMessage = "Invalid asset type")]
        public AssetType AssetType { get; set; }

        public bool IsAssigned { get; set; }

        public int? AssignedToUserId { get; set; }

        public User? AssignedToUser { get; set; }
    }
}
