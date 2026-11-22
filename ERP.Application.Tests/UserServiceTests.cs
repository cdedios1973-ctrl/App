using System;
using ERP.Application.Modules.Users;
using ERP.Application.Modules.Users.Repository;
using ERP.Application.Modules.Users.Service;
using ERP.Domain.Entity;
using Moq;
using Xunit;

namespace ERP.Application.Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserWriteRepository> _mockRepository;
        private readonly UserWriteService _userService;

        public UserServiceTests()
        {
            _mockRepository = new Mock<IUserWriteRepository>();
            _userService = new UserWriteService(_mockRepository.Object);
        }

        [Fact]
        public void Constructor_WhenRepositoryIsNull_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new UserWriteService(null!));
        }

        [Fact]
        public void InsertUser_WhenUserIsNull_ShouldThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _userService.InsertUser(null!));
        }

        [Fact]
        public void InsertUser_WithValidDto_ShouldCallRepositoryInsertAndReturnTrue()
        {
            // Arrange
            var dto = new UserDto(0, "Ana", "García", "Calle Mayor 1", "12345678Z");
            _mockRepository.Setup(r => r.Insert(It.IsAny<User>())).Returns(true);

            // Act
            bool result = _userService.InsertUser(dto);

            // Assert
            Assert.True(result);
            _mockRepository.Verify(
                r => r.Insert(It.Is<User>(u =>
                    u.Id == 0 &&
                    u.Name == "Ana" &&
                    u.Surname == "García" &&
                    u.Address == "Calle Mayor 1" &&
                    u.CountryIdentity == "12345678Z")),
                Times.Once
            );
        }

        [Fact]
        public void UpdateUser_WhenUserIsNull_ShouldThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _userService.UpdateUser(null!));
        }

        [Fact]
        public void UpdateUser_WithValidDto_ShouldCallRepositoryUpdateAndReturnTrue()
        {
            // Arrange
            var dto = new UserDto(5, "Luis", "Pérez", "Av. Andalucía 4", "87654321X");
            _mockRepository.Setup(r => r.Update(It.IsAny<User>())).Returns(true);

            // Act
            bool result = _userService.UpdateUser(dto);

            // Assert
            Assert.True(result);
            _mockRepository.Verify(
                r => r.Update(It.Is<User>(u =>
                    u.Id == 5 &&
                    u.Name == "Luis" &&
                    u.Surname == "Pérez")),
                Times.Once
            );
        }

        [Fact]
        public void DeleteUser_WhenUserIsNull_ShouldThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() => _userService.DeleteUser(null!));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void DeleteUser_WhenIdIsZeroOrNegative_ShouldReturnFalseAndNotCallRepository(long invalidId)
        {
            // Arrange
            var dto = new UserDto(invalidId, "Test", "User", "Dirección", "00000000T");

            // Act
            bool result = _userService.DeleteUser(dto);

            // Assert
            Assert.False(result);
            _mockRepository.Verify(r => r.Delete(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public void DeleteUser_WithValidId_ShouldCallRepositoryDeleteAndReturnTrue()
        {
            // Arrange
            var dto = new UserDto(10, "Elena", "Ruiz", "Plaza Nueva 2", "11223344A");
            _mockRepository.Setup(r => r.Delete(It.IsAny<User>())).Returns(true);

            // Act
            bool result = _userService.DeleteUser(dto);

            // Assert
            Assert.True(result);
            _mockRepository.Verify(r => r.Delete(It.Is<User>(u => u.Id == 10)), Times.Once);
        }
    }
}
