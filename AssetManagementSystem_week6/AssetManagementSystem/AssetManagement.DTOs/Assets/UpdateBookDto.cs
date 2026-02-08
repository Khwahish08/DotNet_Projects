using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Assets
{
    public class UpdateBookDto : UpdateAssetBaseDto
    {
        [Required]
        public string Author { get; set; } = null!;

        [DataType(DataType.Date)]
        public DateTime PublishDate { get; set; }
    }

}
