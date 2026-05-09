using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.Models.Entities
{
    public class SoftwareLicense
    {
        [Key]
        public int SoftwareLicenseId { get; set; }

        public string Name { get; set; }

        public string LicenseKey { get; set; }

        
        public DateTime ExpiryDate { get; set; }



        [ForeignKey("Asset")]
        public int AssetId { get; set; }

        public Asset Asset { get; set; }

    }
}
