using IndoorFarmingBackend.Dtos;
using IndoorFarmingBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace IndoorFarmingBackend.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly IOtpService _otpService;

        public AuthController(IAuthService authService, IUserService userService, IOtpService otpService)
        {
            _authService = authService;
            _userService = userService;
            _otpService = otpService;
        }


        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto dto)
        {
            try
            {
                var response = await _authService.LoginAsync(dto);
                return Ok(response);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            try
            {
                await _userService.RegisterAsync(dto);
                await _otpService.GenerateOtpAsync(dto.Email);
                return Ok(new { message = "Registration successful. OTP sent." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] OtpVerificationDto dto)
        {
            try
            {
                await _otpService.VerifyOtpAsync(dto.Email, dto.Otp);
                await _userService.VerifyUserAsync(dto.Email);
                return Ok(new { message = "Account verified successfully." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

