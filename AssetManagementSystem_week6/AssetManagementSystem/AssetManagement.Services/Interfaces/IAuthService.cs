using AssetManagement.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetManagement.Services.Interfaces
{
    public interface IAuthService
    {
        Task<bool> SignupAsync(SignupDto dto);
        Task<LoginResultDto?> LoginAsync(LoginDto dto);
    }
}
