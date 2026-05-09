using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class AssetSearchResultDto
    {
        public IEnumerable<object> Books { get; set; }
        public IEnumerable<object> Hardware { get; set; }
        public IEnumerable<object> SoftwareLicenses { get; set; }
    }

}
