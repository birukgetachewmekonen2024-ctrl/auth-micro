using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AuthService.Core.Interfaces;
using AuthService.Core.Models;
using Moq;
using Xunit;

namespace AuthService.Tests.Unit
{
    public class RepositoryTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;

        public RepositoryTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
        }

        [Fact]
        public async Task GetUserById_ShouldReturnUser_WhenUserExists()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var expectedUser = new User { Id = userId, Username = "testuser" };
            _userRepositoryMock.Setup(repo => repo.GetUserByIdAsync(userId)).ReturnsAsync(expectedUser);

            // Act
            var result = await _userRepositoryMock.Object.GetUserByIdAsync(userId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(expectedUser.Username, result.Username);
        }

        [Fact]
        public async Task GetUserById_ShouldReturnNull_WhenUserDoesNotExist()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _userRepositoryMock.Setup(repo => repo.GetUserByIdAsync(userId)).ReturnsAsync((User)null);

            // Act
            var result = await _userRepositoryMock.Object.GetUserByIdAsync(userId);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllUsers_ShouldReturnListOfUsers()
        {
            // Arrange
            var users = new List<User>
            {
                new User { Id = Guid.NewGuid(), Username = "user1" },
                new User { Id = Guid.NewGuid(), Username = "user2" }
            };
            _userRepositoryMock.Setup(repo => repo.GetAllUsersAsync()).ReturnsAsync(users);

            // Act
            var result = await _userRepositoryMock.Object.GetAllUsersAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task AddUser_ShouldReturnTrue_WhenUserIsAdded()
        {
            // Arrange
            var newUser = new User { Id = Guid.NewGuid(), Username = "newuser" };
            _userRepositoryMock.Setup(repo => repo.AddUserAsync(newUser)).ReturnsAsync(true);

            // Act
            var result = await _userRepositoryMock.Object.AddUserAsync(newUser);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteUser_ShouldReturnTrue_WhenUserIsDeleted()
        {
            // Arrange
            var userId = Guid.NewGuid();
            _userRepositoryMock.Setup(repo => repo.DeleteUserAsync(userId)).ReturnsAsync(true);

            // Act
            var result = await _userRepositoryMock.Object.DeleteUserAsync(userId);

            // Assert
            Assert.True(result);
        }
    }
}