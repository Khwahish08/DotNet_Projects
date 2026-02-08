using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class AssignAssetDto
    {
        public string AssetCode { get; set; } = null!;
        public string UserEmail { get; set; } = null!;
    }
}
