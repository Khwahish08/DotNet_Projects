using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class AssetSearchItemDto
    {
        public string AssetType { get; set; } = null!;
        public string AssetCode { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string? ExtraInfo { get; set; }  
        public string? AssignedTo { get; set; }
    }

}
