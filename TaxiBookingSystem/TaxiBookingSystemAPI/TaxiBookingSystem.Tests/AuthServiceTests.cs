using Xunit;
using Moq;
using MockQueryable.Moq;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Identity;
using TaxiBookingSystem.Services.Implementations;
using TaxiBookingSystem.DTOs.Auth;
using TaxiBookingSystem.Models.Entities;
using TaxiBookingSystem.Services.Exceptions;
using TaxiBookingSystem.Data.UnitOfWork.Interfaces;
using TaxiBookingSystem.Services.Interfaces;

namespace TaxiBookingSystem.Tests
{
    public class AuthServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ITokenService> _tokenServiceMock;
        private readonly Mock<ILogger<AuthService>> _loggerMock;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _tokenServiceMock = new Mock<ITokenService>();
            _loggerMock = new Mock<ILogger<AuthService>>();

            _authService = new AuthService(
                _unitOfWorkMock.Object,
                _tokenServiceMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task RegisterAsync_EmailAlreadyExists_ShouldThrowConflictException()
        {
            var dto = new RegisterRequestDto
            {
                Email = "test@gmail.com"
            };

            _unitOfWorkMock
                .Setup(x => x.Users.GetByEmailAsync(dto.Email))
                .ReturnsAsync(new User());

            await Assert.ThrowsAsync<ConflictException>(() =>
                _authService.RegisterAsync(dto));
        }

        [Fact]
        public async Task RegisterAsync_InvalidRole_ShouldThrowBadRequestException()
        {
            var dto = new RegisterRequestDto
            {
                Email = "test@gmail.com",
                Role = "InvalidRole"
            };

            _unitOfWorkMock
                .Setup(x => x.Users.GetByEmailAsync(dto.Email))
                .ReturnsAsync((User)null);

            var roles = new List<UserRole>()
                .AsQueryable()
                .BuildMock();

            _unitOfWorkMock
                .Setup(x => x.UserRoles.Query())
                .Returns(roles);

            await Assert.ThrowsAsync<BadRequestException>(() =>
                _authService.RegisterAsync(dto));
        }

        [Fact]
        public async Task RegisterAsync_ValidRequest_ShouldCreateUser()
        {
            var dto = new RegisterRequestDto
            {
                Email = "test@gmail.com",
                Password = "123456",
                FullName = "Test User",
                Role = "Passenger"
            };

            var role = new UserRole
            {
                Id = Guid.NewGuid(),
                UserRoleName = "Passenger"
            };

            _unitOfWorkMock
                .Setup(x => x.Users.GetByEmailAsync(dto.Email))
                .ReturnsAsync((User)null);

            var roles = new List<UserRole> { role }
                .AsQueryable()
                .BuildMock();

            _unitOfWorkMock
                .Setup(x => x.UserRoles.Query())
                .Returns(roles);

            await _authService.RegisterAsync(dto);

            _unitOfWorkMock.Verify(x => x.Users.AddAsync(It.IsAny<User>()), Times.Once);
            _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task LoginAsync_UserNotFound_ShouldThrowNotFoundException()
        {
            var dto = new LoginRequestDto
            {
                Email = "test@gmail.com",
                Password = "123"
            };

            _unitOfWorkMock
                .Setup(x => x.Users.GetByEmailAsync(dto.Email))
                .ReturnsAsync((User)null);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                _authService.LoginAsync(dto));
        }

        [Fact]
        public async Task LoginAsync_InvalidPassword_ShouldThrowUnauthorizedException()
        {
            var hasher = new PasswordHasher<User>();

            var user = new User
            {
                Email = "test@gmail.com"
            };

            user.PasswordHash = hasher.HashPassword(user, "correctPassword");

            var dto = new LoginRequestDto
            {
                Email = "test@gmail.com",
                Password = "wrongPassword"
            };

            _unitOfWorkMock
                .Setup(x => x.Users.GetByEmailAsync(dto.Email))
                .ReturnsAsync(user);

            await Assert.ThrowsAsync<UnauthorizedException>(() =>
                _authService.LoginAsync(dto));
        }

        [Fact]
        public async Task LoginAsync_ValidCredentials_ShouldReturnToken()
        {
            var hasher = new PasswordHasher<User>();

            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = "test@gmail.com",
                UserRole = new UserRole { UserRoleName = "Passenger" }
            };

            user.PasswordHash = hasher.HashPassword(user, "123456");

            var dto = new LoginRequestDto
            {
                Email = "test@gmail.com",
                Password = "123456"
            };

            _unitOfWorkMock
                .Setup(x => x.Users.GetByEmailAsync(dto.Email))
                .ReturnsAsync(user);

            _tokenServiceMock
                .Setup(x => x.GenerateToken(user))
                .Returns("jwt-token");

            var result = await _authService.LoginAsync(dto);

            Assert.NotNull(result);
            Assert.Equal("jwt-token", result.Token);
            Assert.Equal("Passenger", result.Role);
            Assert.Equal(user.Id, result.UserId);
        }
    }
}