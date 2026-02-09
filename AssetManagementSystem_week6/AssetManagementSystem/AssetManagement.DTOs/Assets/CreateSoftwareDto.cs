using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class CreateSoftwareDto : CreateAssetBaseDto
    {
        public string LicenseKey { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
