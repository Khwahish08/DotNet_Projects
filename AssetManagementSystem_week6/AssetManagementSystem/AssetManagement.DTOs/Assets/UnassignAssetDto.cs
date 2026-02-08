using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class UnassignAssetDto
    {
        [Required]
        public string AssetCode { get; set; }
    }
}
