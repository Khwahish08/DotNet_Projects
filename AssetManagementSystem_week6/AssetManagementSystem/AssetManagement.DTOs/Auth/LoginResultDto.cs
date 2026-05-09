using AssetManagement.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.DTOs.Auth
{
    public class LoginResultDto
    {
        public string Token { get; set; }
        public UserRole Role { get; set; }
    }
}
