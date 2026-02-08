using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class UpdateSoftwareDto : UpdateAssetBaseDto
    {
        public string LicenseKey { get; set; } = null!;
        public DateTime ExpiryDate { get; set; }
    }

}
