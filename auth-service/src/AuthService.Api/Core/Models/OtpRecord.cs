using System;

namespace AuthService.Core.Models
{
    public class OtpRecord
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public string Otp { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; }

        public OtpRecord()
        {
            CreatedAt = DateTime.UtcNow;
            ExpiresAt = CreatedAt.AddMinutes(5); // OTP valid for 5 minutes
            IsUsed = false;
        }
    }
}