using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AssetManagement.Models.Enums;

namespace AssetManagement.DTOs.Assets
{
    public class UpdateAssetDto
    {
        public string AssetCode { get; set; }
        public bool IsAssigned { get; set; }
        public AssetType AssetType { get; set; }
    }
}
