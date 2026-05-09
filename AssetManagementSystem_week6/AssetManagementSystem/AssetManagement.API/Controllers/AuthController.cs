using AssetManagement.DTOs.Auth;
using AssetManagement.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagement.API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("signup")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            try
            {
                _logger.LogInformation("Register attempt for Email: {Email}", dto.Email);

                await _authService.RegisterAsync(dto);

                _logger.LogInformation("User registered successfully: {Email}", dto.Email);

                return Ok("User registered successfully");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Registration failed for Email: {Email}", dto.Email);
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            try
            {
                _logger.LogInformation("Login attempt for Email: {Email}", dto.Email);

                var result = await _authService.LoginAsync(dto);

                _logger.LogInformation("Login successful for Email: {Email}", dto.Email);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Login failed for Email: {Email}", dto.Email);
                return Unauthorized(ex.Message);
            }
        }
    }
}
