using AssetManagement.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class AssetResponseDto
    {
        public string AssetCode { get; set; }
        public AssetType AssetType { get; set; }
        public bool IsAssigned { get; set; }

        public string Name { get; set; }

        public string? Author { get; set; }
        public DateTime? PublishDate { get; set; }

        public string? Manufacturer { get; set; }
        public int? WarrantyYears { get; set; }

        public string? LicenseKey { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

}
