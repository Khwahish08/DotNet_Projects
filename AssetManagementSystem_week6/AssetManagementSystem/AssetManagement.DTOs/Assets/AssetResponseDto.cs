using AssetManagement.Models.Enums;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AssetManagement.DTOs.Assets
{
    public class AssetResponseDto
    {
        public string AssetCode { get; set; }
        public AssetType AssetType { get; set; }
        public bool IsAssigned { get; set; }

        public string Name { get; set; }

        public string AssignedToEmail { get; set; }
    }

}

