using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetManagement.Models.Entities
{
    public class Book : BaseEntity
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
