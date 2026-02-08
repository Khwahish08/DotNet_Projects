using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class UpdateHardwareDto : UpdateAssetBaseDto
    {
        public string Manufacturer { get; set; } = null!;
        public int WarrantyYears { get; set; }
    }
}
