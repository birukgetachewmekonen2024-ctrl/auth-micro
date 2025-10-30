using Grpc.Core;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using AuthService.Core.Interfaces;
using AuthService.Core.DTOs;

namespace AuthService.Api.Services
{
    public class GrpcGatewayService : AuthService.AuthServiceBase
    {
        private readonly IAuthService _authService;
        private readonly ILogger<GrpcGatewayService> _logger;

        public GrpcGatewayService(IAuthService authService, ILogger<GrpcGatewayService> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        public override async Task<AuthResponse> Login(AuthRequest request, ServerCallContext context)
        {
            _logger.LogInformation("Login attempt for user: {Username}", request.Username);
            var response = await _authService.LoginAsync(request.Username, request.Password);
            return new AuthResponse
            {
                Token = response.Token,
                Success = response.Success,
                Message = response.Message
            };
        }

        public override async Task<UserInfoResponse> GetUserInfo(UserInfoRequest request, ServerCallContext context)
        {
            _logger.LogInformation("Fetching user info for user ID: {UserId}", request.UserId);
            var userInfo = await _authService.GetUserInfoAsync(request.UserId);
            return new UserInfoResponse
            {
                UserId = userInfo.UserId,
                Username = userInfo.Username,
                Roles = { userInfo.Roles }
            };
        }

        public override async Task<OtpResponse> VerifyOtp(OtpRequest request, ServerCallContext context)
        {
            _logger.LogInformation("Verifying OTP for user: {Username}", request.Username);
            var result = await _authService.VerifyOtpAsync(request.Username, request.Otp);
            return new OtpResponse
            {
                Success = result.Success,
                Message = result.Message
            };
        }
    }
}