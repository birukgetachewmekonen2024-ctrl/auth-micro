using System.Collections.Generic;

namespace AuthService.Core.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public bool IsTwoFactorEnabled { get; set; }
        public ICollection<Role> Roles { get; set; }
        public ICollection<OtpRecord> OtpRecords { get; set; }
    }
}