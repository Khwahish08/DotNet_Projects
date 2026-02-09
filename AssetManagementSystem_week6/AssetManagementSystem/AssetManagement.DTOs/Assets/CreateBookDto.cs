using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class CreateBookDto : CreateAssetBaseDto
    {
        public string Author { get; set; }
        public DateTime PublishDate { get; set; }
    }
}
