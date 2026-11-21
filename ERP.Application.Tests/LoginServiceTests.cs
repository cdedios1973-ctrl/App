using System;
using ERP.Application.Authentication.Dto; // Ajusta el namespace si AuthUserDto está en otra carpeta
using ERP.Application.Authentication.Repository;
using ERP.Application.Authentication.LoginService;
using ERP.Application.Security;
using ERP.Domain.Interfaces.Authentication;
using ERP.Domain.Queries;
using Moq;
using Xunit;

namespace ERP.Application.Tests.Services
{
    public class LoginServiceTests
    {
        private readonly Mock<IAuthUserReadRepository> _mockAuthRepository;
        private readonly Mock<IEnvironmentContext> _mockenvironmentContext;
        private readonly Mock<ISessionContext> _mockSessionContext;
        private readonly LoginService _loginService;

        public LoginServiceTests()
        {
            _mockAuthRepository = new Mock<IAuthUserReadRepository>();
            _mockenvironmentContext = new Mock<IEnvironmentContext>();
            _mockSessionContext = new Mock<ISessionContext>();
            _loginService = new LoginService(_mockAuthRepository.Object, _mockSessionContext.Object, _mockenvironmentContext.Object);
        }

        [Fact]
        public void Execute_WhenUserNameIsEmpty_ShouldThrowBusinessRuleExceptionAndNotCallRepository()
        {
            // Arrange
            var query = new UserLoginQueryDto("", "Password123");

            // Act & Assert
            var ex = Assert.Throws<BusinessRuleException>(() => _loginService.Execute(query));
            Assert.Contains("El campo 'Usuario' es obligatorio.", ex.Message);
            _mockAuthRepository.Verify(r => r.Find(It.IsAny<UserLoginQueryDto>()), Times.Never);
        }

        [Fact]
        public void Execute_WhenPasswordIsEmpty_ShouldThrowBusinessRuleExceptionAndNotCallRepository()
        {
            // Arrange
            var query = new UserLoginQueryDto("carlos", "   " );

            // Act & Assert
            var ex = Assert.Throws<BusinessRuleException>(() => _loginService.Execute(query));
            Assert.Contains("El campo 'Contraseña' es obligatorio.", ex.Message);
            _mockAuthRepository.Verify(r => r.Find(It.IsAny<UserLoginQueryDto>()), Times.Never);
        }

        [Fact]
        public void Execute_WhenBothFieldsAreEmpty_ShouldAccumulateBothErrors()
        {
            // Arrange
            var query = new UserLoginQueryDto("", "");

            // Act & Assert
            var ex = Assert.Throws<BusinessRuleException>(() => _loginService.Execute(query));
            Assert.Contains("El campo 'Usuario' es obligatorio.", ex.Message);
            Assert.Contains("El campo 'Contraseña' es obligatorio.", ex.Message);
        }

        [Fact]
        public void Execute_WhenUserIsNotFoundInRepository_ShouldThrowBusinessRuleException()
        {
            // Arrange
            var query = new UserLoginQueryDto ("inexistente", "Password123");
            _mockAuthRepository.Setup(r => r.Find(query)).Returns((AuthUserDto?)null);

            // Act & Assert
            var ex = Assert.Throws<BusinessRuleException>(() => _loginService.Execute(query));
            Assert.Equal("El usuario o la contraseña no son válidos.", ex.Message);
            _mockSessionContext.Verify(s => s.SetUser(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void Execute_WhenPasswordDoesNotMatch_ShouldThrowBusinessRuleException()
        {
            // Arrange
            string realHash = PasswordHasher.Hash("ClaveCorrecta");
            var query = new UserLoginQueryDto("carlos", "ClaveEquivocada");
            var storedUser = new AuthUserDto(1, "carlos", realHash, "PC-OFICINA");

            _mockAuthRepository.Setup(r => r.Find(query)).Returns(storedUser);

            // Act & Assert
            var ex = Assert.Throws<BusinessRuleException>(() => _loginService.Execute(query));
            Assert.Equal("El usuario o la contraseña no son válidos.", ex.Message);
            _mockSessionContext.Verify(s => s.SetUser(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public void Execute_WithValidCredentials_ShouldSetUserInSessionContext()
        {
            // Arrange
            string plainPassword = "MiPasswordSegura123";
            string hashedPassword = PasswordHasher.Hash(plainPassword);
            var query = new UserLoginQueryDto("carlos", plainPassword);
            var storedUser = new AuthUserDto(42, "carlos", hashedPassword, "PC-MALAGA");

            // ✨ CORRECCIÓN: Simulamos que la máquina actual desde la que se ejecuta es PC-MALAGA
            _mockenvironmentContext.Setup(e => e.GetMachineIdentity()).Returns("PC-MALAGA");

            _mockAuthRepository.Setup(r => r.Find(query)).Returns(storedUser);

            // Act
            _loginService.Execute(query);

            // Assert
            _mockSessionContext.Verify(s => s.SetUser(42, "carlos", "PC-MALAGA"), Times.Once);
        }

    }
}
