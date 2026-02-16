using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagement.Models.Entities
{
    public class Asset : BaseEntity
    {
        [Key]
        public int AssetId { get; set; }

        public string AssetCode { get; set; }

        [ForeignKey("AssetType")]
        public int AssetTypeId {  get; set; }

        public bool IsAssigned { get; set; } = false;

        public Book? Book { get; set; }
        public Hardware? Hardware { get; set; }
        public SoftwareLicense? SoftwareLicense { get; set; }

        public AssetType AssetType {  get; set; }
    }
}
