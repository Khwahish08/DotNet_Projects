using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class AssignedAssetDto
    {
        public string AssetCode { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string AssignedToEmail { get; set; } = null!;
    }
}
