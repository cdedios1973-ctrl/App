using ERP.Application.DTO; // Ajusta el namespace si tus DTOs están en otra carpeta
using ERP.Application.Interfaces; // Ajusta según la ubicación de tus interfaces
using ERP.Domain.Interfaces.Config;
using ERP.Domain.Interfaces.Authentication;
using ERP.Domain.Queries;
using ERP.Infrastructure.Sqlite; // Ajusta según tu namespace real
using Moq;
using System;
using Xunit;

namespace ERP.Application.Tests.Infrastructure
{
    public class SqliteAuthUserRepositoryTests
    {
        private readonly Mock<IConnectionStringService> _mockConnectionService;
        private readonly Mock<IEnvironmentContext> _mockEnvironmentContext;

        public SqliteAuthUserRepositoryTests()
        {
            // Configuración base válida para todos los tests
            _mockConnectionService = new Mock<IConnectionStringService>();
            _mockEnvironmentContext = new Mock<IEnvironmentContext>();

            _mockEnvironmentContext.Setup(e => e.GetMachineIdentity()).Returns("PC-TEST");
            _mockEnvironmentContext.Setup(e => e.GetCurrentUserIdentity()).Returns("USER-TEST");
        }

        [Fact]
        public void Constructor_WhenConnectionServiceIsNull_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new SqliteAuthUserRepository(null!, _mockEnvironmentContext.Object));
        }

        [Fact]
        public void Constructor_WhenEnvironmentContextIsNull_ShouldThrowArgumentNullException()
        {
            Assert.Throws<ArgumentNullException>(() =>
                new SqliteAuthUserRepository(_mockConnectionService.Object, null!));
        }

        [Theory]
        [InlineData(null, "USER-TEST")]
        [InlineData("", "USER-TEST")]
        [InlineData("PC-TEST", null)]
        [InlineData("PC-TEST", "   ")]
        public void Find_WhenIdentityIsMissing_ShouldThrowUnauthorizedAccessException(string? machine, string? user)
        {
            // Arrange
            _mockEnvironmentContext.Setup(e => e.GetMachineIdentity()).Returns(machine!);
            _mockEnvironmentContext.Setup(e => e.GetCurrentUserIdentity()).Returns(user!);

            var repository = new SqliteAuthUserRepository(_mockConnectionService.Object, _mockEnvironmentContext.Object);
            var query = new UserLoginQueryDto("admin", "1234");

            // Act & Assert
            Assert.Throws<UnauthorizedAccessException>(() => repository.Find(query));
        }

        [Fact]
        public void Find_WhenQueryIsNull_ShouldThrowArgumentNullException()
        {
            // Arrange
            var repository = new SqliteAuthUserRepository(_mockConnectionService.Object, _mockEnvironmentContext.Object);

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => repository.Find(null!));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void Find_WhenUserNameIsInvalid_ShouldThrowArgumentException(string? invalidUserName)
        {
            // Arrange
            var repository = new SqliteAuthUserRepository(_mockConnectionService.Object, _mockEnvironmentContext.Object);
            var query = new UserLoginQueryDto(invalidUserName!, "1234");

            // Act & Assert
            Assert.ThrowsAny<ArgumentException>(() => repository.Find(query));
        }
    }
}
