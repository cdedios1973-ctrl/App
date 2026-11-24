using ERP.Application.Common;
using ERP.Application.Modules.Users;
using ERP.Application.Modules.Users.Repository;
using ERP.Application.Modules.Users.Service;
using ERP.Domain.Entity;
using ERP.Domain.Interfaces.Authentication;
using Moq;
using System;
using System.Security;
using Xunit;

namespace ERP.Application.Tests.Services
{
    public class UserServiceTests
    {
        private readonly Mock<IUserWriteRepository> _mockRepository;
        private readonly Mock<ISessionContext> _mockSessionContext;
        private readonly UserWriteService _userService;

        public UserServiceTests()
        {
            _mockRepository = new Mock<IUserWriteRepository>();
            _mockSessionContext = new Mock<ISessionContext>();

            // Simulamos que hay un usuario autenticado con ID = 1 por defecto
            _mockSessionContext.Setup(s => s.GetCurrentUserId()).Returns(1);

            _userService = new UserWriteService(_mockRepository.Object, _mockSessionContext.Object);
        }

        [Fact]
        public void Constructor_WhenRepositoryIsNull_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() => new UserWriteService(null!, _mockSessionContext.Object));
        }

        [Fact]
        public void Constructor_WhenSessionContextIsNull_ShouldThrowSecurityException()
        {
            Assert.Throws<SecurityException>(() => new UserWriteService(_mockRepository.Object, null!));
        }

        [Fact]
        public void InsertUser_WhenUserIsNotAuthenticated_ShouldReturnFailure()
        {
            // Arrange: Simulamos usuario no logueado (ID = 0)
            _mockSessionContext.Setup(s => s.GetCurrentUserId()).Returns(0);
            var dto = new UserDto(0, "Ana", "García", "Calle Mayor 1", "12345678Z", "ADMIN", 1);

            // Act
            OperationResult result = _userService.InsertUser(dto);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Contains("Usuario sin permisos", result.Errors);
            _mockRepository.Verify(r => r.Insert(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public void InsertUser_WhenUserIsNull_ShouldReturnFailure()
        {
            OperationResult result = _userService.InsertUser(null!);

            Assert.False(result.IsSuccess);
            Assert.Contains("Los datos del usuario no pueden ser nulos.", result.Errors);
        }

        [Fact]
        public void InsertUser_WithValidDto_ShouldCallRepositoryInsertAndReturnSuccess()
        {
            // Arrange
            var dto = new UserDto(0, "Ana", "García", "Calle Mayor 1", "12345678Z", "", 0);
            _mockRepository.Setup(r => r.Insert(It.IsAny<User>())).Returns(true);

            // Act
            OperationResult result = _userService.InsertUser(dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);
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
        public void UpdateUser_WhenUserIsNull_ShouldReturnFailure()
        {
            OperationResult result = _userService.UpdateUser(null!);

            Assert.False(result.IsSuccess);
        }

        [Fact]
        public void UpdateUser_WithValidDto_ShouldCallRepositoryUpdateAndReturnSuccess()
        {
            // Arrange
            var dto = new UserDto(5, "Luis", "Pérez", "Av. Andalucía 4", "87654321X", "WHAREHOUSE", 1);
            _mockRepository.Setup(r => r.Update(It.IsAny<User>())).Returns(true);

            // Act
            OperationResult result = _userService.UpdateUser(dto);

            // Assert
            Assert.True(result.IsSuccess);
            _mockRepository.Verify(
                r => r.Update(It.Is<User>(u =>
                    u.Id == 5 &&
                    u.Name == "Luis" &&
                    u.Surname == "Pérez")),
                Times.Once
            );
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void DeleteUser_WhenIdIsZeroOrNegative_ShouldReturnFailureAndNotCallRepository(long invalidId)
        {
            // Arrange
            var dto = new UserDto(invalidId, "Test", "User", "Dirección", "00000000T", "ACCOUNTING", 1);

            // Act
            OperationResult result = _userService.DeleteUser(dto);

            // Assert
            Assert.False(result.IsSuccess);
            _mockRepository.Verify(r => r.Delete(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public void DeleteUser_WithValidId_ShouldCallRepositoryDeleteAndReturnSuccess()
        {
            // Arrange
            var dto = new UserDto(10, "Elena", "Ruiz", "Plaza Nueva 2", "11223344A", "MANAGEMENT", 1);
            _mockRepository.Setup(r => r.Delete(It.IsAny<User>())).Returns(true);

            // Act
            OperationResult result = _userService.DeleteUser(dto);

            // Assert
            Assert.True(result.IsSuccess);
            _mockRepository.Verify(r => r.Delete(It.Is<User>(u => u.Id == 10)), Times.Once);
        }
    }
}
