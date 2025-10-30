namespace AuthService.Core.DTOs
{
    public class AuthResponse
    {
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; }
        public string UserId { get; set; }
        public string Message { get; set; }
    }

    public class TwoFactorAuthResponse
    {
        public bool IsSuccessful { get; set; }
        public string Otp { get; set; }
        public string Message { get; set; }
    }

    public class UserInfoResponse
    {
        public string UserId { get; set; }
        public string Username { get; set; }
        public IList<string> Roles { get; set; }
    }
}