using AssetManagement.Data.UnitOfWork.Interfaces;
using AssetManagement.DTOs.Auth;
using AssetManagement.Models.Entities;
using AssetManagement.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;

namespace AssetManagement.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IUnitOfWork unitOfWork, ITokenService tokenService, ILogger<AuthService> logger)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            _logger.LogInformation("Registration attempt for Email: {Email}", dto.Email);

            var existingUser = await _unitOfWork.Users
                .GetAll()
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (existingUser != null)
            {
                _logger.LogWarning("Registration failed. Email already exists: {Email}", dto.Email);
                throw new Exception("Email already exists");
            }

            var employeeRole = await _unitOfWork.UserRoles
                .GetAll()
                .FirstOrDefaultAsync(r => r.RoleName == "Employee");

            if (employeeRole == null)
            {
                _logger.LogError("Employee role not found during registration.");
                throw new Exception("Employee role not found");
            }

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Password = HashPassword(dto.Password),
                UserRoleId = employeeRole.UserRoleId
            };

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("User registered successfully: {Email}", dto.Email);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            _logger.LogInformation("Login attempt for Email: {Email}", dto.Email);

            var user = await _unitOfWork.Users
                .GetAll()
                .Include(u => u.UserRole)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null)
            {
                _logger.LogWarning("Login failed. User not found: {Email}", dto.Email);
                throw new Exception("Invalid credentials");
            }

            if (!VerifyPassword(dto.Password, user.Password))
            {
                _logger.LogWarning("Login failed. Invalid password for Email: {Email}", dto.Email);
                throw new Exception("Invalid credentials");
            }

            var token = _tokenService.GenerateToken(user);

            _logger.LogInformation("Login successful. Token generated for Email: {Email}", dto.Email);

            return new AuthResponseDto
            {
                Token = token,
                FullName = user.FullName,
                Role = user.UserRole.RoleName
            };
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        private bool VerifyPassword(string inputPassword, string storedHash)
        {
            return HashPassword(inputPassword) == storedHash;
        }
    }
}
