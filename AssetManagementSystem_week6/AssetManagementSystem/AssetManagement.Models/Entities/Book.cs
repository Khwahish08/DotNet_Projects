using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.Models.Entities
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        public string Name { get; set; }

        public string Author { get; set; }

        public DateTime PublishDate { get; set; }


        [ForeignKey("Asset")]
        public int AssetId { get; set; }

        public Asset Asset { get; set; }
    }
}
