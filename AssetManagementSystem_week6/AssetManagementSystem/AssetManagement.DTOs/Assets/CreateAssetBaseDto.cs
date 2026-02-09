using AssetManagement.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public abstract class CreateAssetBaseDto
    {
        public string Name { get; set; }
    }
}
