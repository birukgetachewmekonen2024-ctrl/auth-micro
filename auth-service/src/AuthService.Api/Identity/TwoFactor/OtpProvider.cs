using System;
using System.Threading.Tasks;
using OtpNet;

namespace AuthService.Identity.TwoFactor
{
    public class OtpProvider
    {
        private readonly int _otpLength;
        private readonly int _timeStep;
        private readonly string _secretKey;

        public OtpProvider(string secretKey, int otpLength = 6, int timeStep = 30)
        {
            _secretKey = secretKey;
            _otpLength = otpLength;
            _timeStep = timeStep;
        }

        public string GenerateOtp()
        {
            var otpKey = Base32Encoding.ToBytes(_secretKey);
            var totp = new Totp(otpKey, step: _timeStep);
            return totp.ComputeTotp().PadLeft(_otpLength, '0');
        }

        public bool ValidateOtp(string otp, long timeStep)
        {
            var otpKey = Base32Encoding.ToBytes(_secretKey);
            var totp = new Totp(otpKey, step: _timeStep);
            return totp.VerifyTotp(otp, out _, VerificationWindow: 1);
        }
    }
}