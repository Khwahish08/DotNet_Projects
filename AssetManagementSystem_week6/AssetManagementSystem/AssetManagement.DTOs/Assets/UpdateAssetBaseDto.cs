using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{

    public class UpdateAssetBaseDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = null!;
    }

}
