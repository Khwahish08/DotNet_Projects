using TaxiBookingSystem.DTOs.Auth;

namespace TaxiBookingSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(IAuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto dto)
        {
            _logger.LogInformation("Registration attempt for Email: {Email}", dto.Email);

            await _authService.RegisterAsync(dto);

            _logger.LogInformation("Registration successful for Email: {Email}", dto.Email);

            return Ok(new { message = "Registration successful." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto dto)
        {
            _logger.LogInformation("Login attempt for Email: {Email}", dto.Email);

            var result = await _authService.LoginAsync(dto);

            _logger.LogInformation("Login successful. Token generated for Email: {Email}", dto.Email);

            return Ok(result);
        }
    }
}