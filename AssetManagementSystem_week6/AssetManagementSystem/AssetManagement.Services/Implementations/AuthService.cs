using AssetManagement.Services.Interfaces;
using AssetManagement.DTOs.Auth;
using AssetManagement.Data.Repositories.Interfaces;
using AssetManagement.Models.Entities;
using AssetManagement.Models.Enums;

namespace AssetManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;

        public AuthService(
            IUserRepository userRepository,
            ITokenService tokenService)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
        }

        public async Task<bool> SignupAsync(SignupDto dto)
        {
            var existingUser = await _userRepository.GetByEmailAsync(dto.Email);
            if (existingUser != null)
                return false;

            var user = new User
            {
                Email = dto.Email,
                Password = dto.Password,
                FullName = dto.FullName,
                Role = UserRole.Employee
            };

            await _userRepository.AddAsync(user);
            return true;
        }


        public async Task<LoginResultDto?> LoginAsync(LoginDto dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null)
                return null;

            if (user.Password != dto.Password)
                return null;

            var token = _tokenService.GenerateToken(user);

            return new LoginResultDto
            {
                Token = token,
                Role = user.Role
            };
        }
    }
}
