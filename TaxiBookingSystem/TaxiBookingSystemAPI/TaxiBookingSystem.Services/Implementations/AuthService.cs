using Microsoft.AspNetCore.Identity;
using TaxiBookingSystem.DTOs.Auth;

namespace TaxiBookingSystem.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ITokenService _tokenService;
        private readonly PasswordHasher<User> _passwordHasher;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IUnitOfWork unitOfWork, ITokenService tokenService, ILogger<AuthService> logger)
        {
            _unitOfWork = unitOfWork;
            _tokenService = tokenService;
            _passwordHasher = new PasswordHasher<User>();
            _logger = logger;
        }

        public async Task RegisterAsync(RegisterRequestDto dto)
        {
            _logger.LogInformation("Attempting to register user with Email: {Email}", dto.Email);

            var existingUser = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
            if (existingUser != null)
            {
                _logger.LogWarning("Registration failed. Email {Email} already exists.", dto.Email);
                throw new ConflictException("Email already exists.");
            }

            var role = await _unitOfWork.UserRoles
                .Query()
                .FirstOrDefaultAsync(r => r.UserRoleName == dto.Role);

            if (role == null)
            {
                _logger.LogWarning("Registration failed. Invalid role '{Role}' for Email: {Email}", dto.Role, dto.Email);
                throw new BadRequestException("Invalid role.");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                UserRoleId = role.Id
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("User registered successfully with Email: {Email}, UserId: {UserId}", user.Email, user.Id);
        }

        public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
        {
            _logger.LogInformation("Attempting login for Email: {Email}", dto.Email);

            var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email);
            if (user == null)
            {
                _logger.LogWarning("Login failed. User not found for Email: {Email}", dto.Email);
                throw new NotFoundException("Invalid credentials.");
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                _logger.LogWarning("Login failed. Invalid password for Email: {Email}", dto.Email);
                throw new UnauthorizedException("Invalid credentials.");
            }

            var token = _tokenService.GenerateToken(user);

            _logger.LogInformation("Login successful for Email: {Email}, UserId: {UserId}", user.Email, user.Id);

            return new AuthResponseDto
            {
                Token = token,
                Role = user.UserRole.UserRoleName,
                UserId = user.Id   
            };
        }
    }
}