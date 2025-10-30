namespace AuthService.Core.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponses.LoginResponse> LoginAsync(AuthRequests.LoginRequest request);
        Task<string> GenerateJwtTokenAsync(string username);
        Task<bool> VerifyOtpAsync(string username, string otp);
        Task<AuthResponses.RegisterResponse> RegisterAsync(AuthRequests.RegisterRequest request);
        Task<AuthResponses.UserInfoResponse> GetUserInfoAsync(string username);
    }
}