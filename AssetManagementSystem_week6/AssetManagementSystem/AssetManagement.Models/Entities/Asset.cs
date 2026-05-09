using AssetManagement.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.Models.Entities
{
    public class Asset
    {
        [Key]
        public int AssetId { get; set; }

        public string AssetCode { get; set; }

        public AssetType AssetType { get; set; }

        public bool IsAssigned { get; set; }

        public int? AssignedToUserId { get; set; }

        public User? AssignedToUser { get; set; }

        public Book? Book { get; set; }
        public Hardware? Hardware { get; set; }
        public SoftwareLicense? SoftwareLicense { get; set; }
    }
}
