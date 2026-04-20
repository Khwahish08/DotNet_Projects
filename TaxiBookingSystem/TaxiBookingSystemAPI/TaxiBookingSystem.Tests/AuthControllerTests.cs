using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using TaxiBookingSystem.API.Controllers;
using TaxiBookingSystem.Services.Interfaces;
using TaxiBookingSystem.DTOs.Auth;

namespace TaxiBookingSystem.Tests
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _authServiceMock;
        private readonly Mock<ILogger<AuthController>> _loggerMock;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _authServiceMock = new Mock<IAuthService>();
            _loggerMock = new Mock<ILogger<AuthController>>();

            _controller = new AuthController(
                _authServiceMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task Register_ShouldReturnOk_WhenRegistrationSuccessful()
        {
            var dto = new RegisterRequestDto
            {
                Email = "test@gmail.com",
                Password = "123456",
                FullName = "Test User",
                Role = "Passenger"
            };

            _authServiceMock
                .Setup(x => x.RegisterAsync(dto))
                .Returns(Task.CompletedTask);

            var result = await _controller.Register(dto);

            var okResult = Assert.IsType<OkObjectResult>(result);

            Assert.Equal(200, okResult.StatusCode);
        }

        [Fact]
        public async Task Login_ShouldReturnToken_WhenCredentialsValid()
        {
            var dto = new LoginRequestDto
            {
                Email = "test@gmail.com",
                Password = "123456"
            };

            var loginResponse = new AuthResponseDto
            {
                Token = "jwt-token",
                Role = "Passenger",
                UserId = Guid.NewGuid()
            };

            _authServiceMock
                .Setup(x => x.LoginAsync(dto))
                .ReturnsAsync(loginResponse);

            var result = await _controller.Login(dto);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = Assert.IsType<AuthResponseDto>(okResult.Value);

            Assert.Equal("jwt-token", value.Token);
            Assert.Equal("Passenger", value.Role);
        }
    }
}