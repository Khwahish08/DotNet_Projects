using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagement.Models.Entities
{
    public class Hardware : BaseEntity
    {
        [Key]
        public int HardwareId { get; set; }

        public string Name { get; set; }

        public string Manufacturer { get; set; }

        public int WarrantyYears { get; set; }


        [ForeignKey("Asset")]
        public int AssetId { get; set; }

        public Asset Asset { get; set; }

    }
}
