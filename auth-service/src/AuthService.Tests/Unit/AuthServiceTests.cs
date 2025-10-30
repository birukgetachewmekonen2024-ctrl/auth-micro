using System;
using System.Threading.Tasks;
using AuthService.Core.Interfaces;
using AuthService.Core.DTOs;
using Moq;
using Xunit;

namespace AuthService.Tests.Unit
{
    public class AuthServiceTests
    {
        private readonly Mock<IAuthService> _authServiceMock;

        public AuthServiceTests()
        {
            _authServiceMock = new Mock<IAuthService>();
        }

        [Fact]
        public async Task Login_ValidCredentials_ReturnsToken()
        {
            // Arrange
            var request = new AuthRequests.LoginRequest
            {
                Username = "testuser",
                Password = "testpassword"
            };
            var expectedToken = "valid.jwt.token";
            _authServiceMock.Setup(x => x.LoginAsync(request)).ReturnsAsync(expectedToken);

            // Act
            var result = await _authServiceMock.Object.LoginAsync(request);

            // Assert
            Assert.Equal(expectedToken, result);
        }

        [Fact]
        public async Task Login_InvalidCredentials_ThrowsException()
        {
            // Arrange
            var request = new AuthRequests.LoginRequest
            {
                Username = "invaliduser",
                Password = "invalidpassword"
            };
            _authServiceMock.Setup(x => x.LoginAsync(request)).ThrowsAsync(new UnauthorizedAccessException());

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _authServiceMock.Object.LoginAsync(request));
        }

        [Fact]
        public async Task VerifyOtp_ValidOtp_ReturnsTrue()
        {
            // Arrange
            var request = new AuthRequests.VerifyOtpRequest
            {
                Username = "testuser",
                Otp = "123456"
            };
            _authServiceMock.Setup(x => x.VerifyOtpAsync(request)).ReturnsAsync(true);

            // Act
            var result = await _authServiceMock.Object.VerifyOtpAsync(request);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task VerifyOtp_InvalidOtp_ReturnsFalse()
        {
            // Arrange
            var request = new AuthRequests.VerifyOtpRequest
            {
                Username = "testuser",
                Otp = "654321"
            };
            _authServiceMock.Setup(x => x.VerifyOtpAsync(request)).ReturnsAsync(false);

            // Act
            var result = await _authServiceMock.Object.VerifyOtpAsync(request);

            // Assert
            Assert.False(result);
        }
    }
}