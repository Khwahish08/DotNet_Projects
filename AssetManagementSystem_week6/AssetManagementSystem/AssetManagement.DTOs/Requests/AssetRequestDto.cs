using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Requests
{
    public class AssetRequestDto
    {
        public string AssetCode { get; set; }
        public string AssetName { get; set; }
        public string UserEmail { get; set; }
    }

}
