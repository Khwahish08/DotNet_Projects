using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class CreateHardwareDto : CreateAssetBaseDto
    {
        public string Manufacturer { get; set; }
        public int WarrantyYears { get; set; }
    }

}
