using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class AssetDto
    {
        public string AssetCode { get; set; }
        public string AssetType { get; set; }
        public bool IsAssigned { get; set; }
        public string? AssignedToUserName { get; set; }
        public string? Name { get; set; }
    }

}
