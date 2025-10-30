using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using AuthService.Core.DTOs;
using AuthService.Core.Interfaces;
using AuthService.Identity.Jwt;
using AuthService.Identity.TwoFactor;

namespace AuthService.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AuthController> _logger;
        private readonly JwtTokenService _jwtTokenService;
        private readonly TwoFactorService _twoFactorService;

        public AuthController(IAuthService authService, ILogger<AuthController> logger, JwtTokenService jwtTokenService, TwoFactorService twoFactorService)
        {
            _authService = authService;
            _logger = logger;
            _jwtTokenService = jwtTokenService;
            _twoFactorService = twoFactorService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] AuthRequests.LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);
            if (result.IsSuccess)
            {
                var token = _jwtTokenService.GenerateToken(result.User);
                return Ok(new AuthResponses.LoginResponse { Token = token });
            }
            return Unauthorized(result.ErrorMessage);
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] AuthRequests.VerifyOtpRequest request)
        {
            var result = await _twoFactorService.VerifyOtpAsync(request);
            if (result.IsSuccess)
            {
                return Ok(new AuthResponses.OtpVerificationResponse { Message = "OTP verified successfully." });
            }
            return BadRequest(result.ErrorMessage);
        }

        [HttpGet("user-info/{userId}")]
        public async Task<IActionResult> GetUserInfo(string userId)
        {
            var userInfo = await _authService.GetUserInfoAsync(userId);
            if (userInfo != null)
            {
                return Ok(userInfo);
            }
            return NotFound("User not found.");
        }
    }
}