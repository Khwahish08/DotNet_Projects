using System.ComponentModel.DataAnnotations;

namespace AssetManagement.Models.Entities
{
    public class AssetType : BaseEntity
    {
        [Key]
        public int AssetTypeId {  get; set; }
        public string AssetTypeName {  get; set; }

        public ICollection<Asset> Assets { get; set; }

    }
}
