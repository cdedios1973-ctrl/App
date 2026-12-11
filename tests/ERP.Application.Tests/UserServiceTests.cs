using ERP.Application.Common;
using ERP.Application.Modules.MasterData.Users;
using ERP.Application.Modules.MasterData.Users.Repository;
using ERP.Application.Modules.MasterData.Users.Service;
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
        private readonly Mock<IUserWriteRepository> _mockWriteRepository;
        private readonly Mock<IUserReadRepository> _mockReadRepository; // 1. Nuevo mock
        private readonly Mock<ISessionContext> _mockSessionContext;
        private readonly UserWriteService _userService;

        public UserServiceTests()
        {
            _mockWriteRepository = new Mock<IUserWriteRepository>();
            _mockReadRepository = new Mock<IUserReadRepository>(); // 2. Inicializamos el nuevo mock
            _mockSessionContext = new Mock<ISessionContext>();

            // Simulamos que hay un usuario autenticado con ID = 1 por defecto
            _mockSessionContext.Setup(s => s.GetCurrentUserId()).Returns(1);

            // Por defecto, simulamos que el DNI/NIF NO existe en la base de datos (devuelve false)
            _mockReadRepository
                .Setup(r => r.SearchByCountryIdentity(It.IsAny<UserFilterDto>()))
                .Returns(false);

            // 3. Respetamos el nuevo orden del constructor: (Session, WriteRepo, ReadRepo)
            _userService = new UserWriteService(
                _mockSessionContext.Object,
                _mockWriteRepository.Object,
                _mockReadRepository.Object);
        }

        [Fact]
        public void Constructor_WhenSessionContextIsNull_ShouldThrowSecurityException()
        {
            Assert.Throws<SecurityException>(() =>
                new UserWriteService(null!, _mockWriteRepository.Object, _mockReadRepository.Object));
        }

        [Fact]
        public void Constructor_WhenWriteRepositoryIsNull_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new UserWriteService(_mockSessionContext.Object, null!, _mockReadRepository.Object));
        }

        // Nuevo test para comprobar la validación del nuevo repositorio en el constructor
        [Fact]
        public void Constructor_WhenReadRepositoryIsNull_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new UserWriteService(_mockSessionContext.Object, _mockWriteRepository.Object, null!));
        }

        [Fact]
        public void InsertUser_WhenUserIsNotAuthenticated_ShouldReturnFailure()
        {
            // Arrange: Simulamos usuario no logueado (ID = 0)
            _mockSessionContext.Setup(s => s.GetCurrentUserId()).Returns(0);
            var dto = new UserDto(0, "Ana", "García", "Calle Mayor 1", "12345678Z", 1, true);

            // Act
            OperationResult result = _userService.InsertUser(dto);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Contains("Usuario sin permisos", result.Errors);
            _mockWriteRepository.Verify(r => r.Insert(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public void InsertUser_WhenUserIsNull_ShouldReturnFailure()
        {
            OperationResult result = _userService.InsertUser(null!);

            Assert.False(result.IsSuccess);
            Assert.Contains("Los datos del usuario no pueden ser nulos.", result.Errors);
        }

        // Nuevo test: Comprueba qué pasa si el DNI/NIF ya existe en la BD
        [Fact]
        public void InsertUser_WhenCountryIdentityAlreadyExists_ShouldReturnFailureAndNotInsert()
        {
            // Arrange: Cambiamos el comportamiento del mock para este test concreto (devuelve true)
            var dto = new UserDto(0, "Ana", "García", "Calle Mayor 1", "12345678Z", 1, true);
            _mockReadRepository
                .Setup(r => r.SearchByCountryIdentity(It.Is<UserFilterDto>(f => f.CountryIdentity == "12345678Z")))
                .Returns(true);

            // Act
            OperationResult result = _userService.InsertUser(dto);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Contains("Ya existe un usuario con este Identificador.", result.Errors);
            // Verificamos que NUNCA llegó a intentar insertar en la base de datos
            _mockWriteRepository.Verify(r => r.Insert(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public void InsertUser_WithValidDto_ShouldCallRepositoryInsertAndReturnSuccess()
        {
            // Arrange
            var dto = new UserDto(0, "Ana", "García", "Calle Mayor 1", "12345678Z", 0, true);
            _mockWriteRepository.Setup(r => r.Insert(It.IsAny<User>())).Returns(true);

            // Act
            OperationResult result = _userService.InsertUser(dto);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Errors);
            _mockWriteRepository.Verify(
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
            var dto = new UserDto(5, "Luis", "Pérez", "Av. Andalucía 4", "87654321X", 3, true);
            _mockWriteRepository.Setup(r => r.Update(It.IsAny<User>())).Returns(true);

            // Act
            OperationResult result = _userService.UpdateUser(dto);

            // Assert
            Assert.True(result.IsSuccess);
            _mockWriteRepository.Verify(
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
            var dto = new UserDto(invalidId, "Test", "User", "Dirección", "00000000T", 2, false);

            // Act
            OperationResult result = _userService.DeleteUser(dto);

            // Assert
            Assert.False(result.IsSuccess);
            _mockWriteRepository.Verify(r => r.Delete(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public void DeleteUser_WithValidId_ShouldCallRepositoryDeleteAndReturnSuccess()
        {
            // Arrange
            var dto = new UserDto(10, "Elena", "Ruiz", "Plaza Nueva 2", "11223344A", 2, true);
            _mockWriteRepository.Setup(r => r.Delete(It.IsAny<User>())).Returns(true);

            // Act
            OperationResult result = _userService.DeleteUser(dto);

            // Assert
            Assert.True(result.IsSuccess);
            _mockWriteRepository.Verify(r => r.Delete(It.Is<User>(u => u.Id == 10)), Times.Once);
        }
    }
}
