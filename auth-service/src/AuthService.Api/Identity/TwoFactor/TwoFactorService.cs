using System;
using System.Threading.Tasks;
using AuthService.Core.Interfaces;
using AuthService.Core.Models;
using Microsoft.Extensions.Logging;

namespace AuthService.Identity.TwoFactor
{
    public class TwoFactorService
    {
        private readonly IUserRepository _userRepository;
        private readonly IOtpProvider _otpProvider;
        private readonly ILogger<TwoFactorService> _logger;

        public TwoFactorService(IUserRepository userRepository, IOtpProvider otpProvider, ILogger<TwoFactorService> logger)
        {
            _userRepository = userRepository;
            _otpProvider = otpProvider;
            _logger = logger;
        }

        public async Task<bool> SendOtpAsync(string userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null)
            {
                _logger.LogWarning("User not found: {UserId}", userId);
                return false;
            }

            var otp = _otpProvider.GenerateOtp();
            var otpRecord = new OtpRecord
            {
                UserId = userId,
                Otp = otp,
                ExpiryTime = DateTime.UtcNow.AddMinutes(5) // OTP valid for 5 minutes
            };

            await _userRepository.SaveOtpRecordAsync(otpRecord);
            // Logic to send OTP to user (e.g., via SMS or email) goes here

            _logger.LogInformation("OTP sent to user: {UserId}", userId);
            return true;
        }

        public async Task<bool> VerifyOtpAsync(string userId, string otp)
        {
            var otpRecord = await _userRepository.GetOtpRecordAsync(userId);
            if (otpRecord == null || otpRecord.ExpiryTime < DateTime.UtcNow)
            {
                _logger.LogWarning("OTP record not found or expired for user: {UserId}", userId);
                return false;
            }

            if (otpRecord.Otp != otp)
            {
                _logger.LogWarning("Invalid OTP for user: {UserId}", userId);
                return false;
            }

            // OTP is valid, proceed with authentication
            await _userRepository.DeleteOtpRecordAsync(userId);
            _logger.LogInformation("OTP verified for user: {UserId}", userId);
            return true;
        }
    }
}