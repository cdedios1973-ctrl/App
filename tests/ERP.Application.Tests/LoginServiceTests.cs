using System;
using ERP.Application.Authentication.Dto;
using ERP.Application.Authentication.Repository;
using ERP.Application.Authentication.LoginService;
using ERP.Application.Security;
using ERP.Domain.Interfaces.Authentication;
using Moq;
using Xunit;
using ERP.Application.Authentication;

namespace ERP.Application.Tests.Services;

public class LoginServiceTests
{
    private readonly Mock<IAuthUserReadRepository> _mockAuthRepository;
    private readonly Mock<IEnvironmentContext> _mockEnvironmentContext;
    private readonly Mock<ISessionContext> _mockSessionContext;
    private readonly LoginService _loginService;

    public LoginServiceTests()
    {
        _mockAuthRepository = new Mock<IAuthUserReadRepository>();
        _mockEnvironmentContext = new Mock<IEnvironmentContext>();
        _mockSessionContext = new Mock<ISessionContext>();
        _loginService = new LoginService(
            _mockAuthRepository.Object,
            _mockSessionContext.Object,
            _mockEnvironmentContext.Object);
    }

    [Theory]
    [InlineData("", "Password123")]
    [InlineData("carlos", "   ")]
    [InlineData("", "")]
    public void Execute_WhenCredentialsAreEmpty_ShouldReturnFailureAndNotCallRepository(string userName, string password)
    {
        // Arrange
        var query = new UserLoginQueryDto(userName, password);

        // Act
        var result = _loginService.Execute(query);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Debe rellenar los campos 'Usuario' y 'Contraseña'.", result.Errors);
        _mockAuthRepository.Verify(r => r.Find(It.IsAny<UserLoginQueryDto>()), Times.Never);
    }

    [Fact]
    public void Execute_WhenUserIsNotFoundInRepository_ShouldReturnFailure()
    {
        // Arrange
        var query = new UserLoginQueryDto("inexistente", "Password123");
        _mockAuthRepository.Setup(r => r.Find(query)).Returns((AuthUserDto?)null);

        // Act
        var result = _loginService.Execute(query);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Credenciales incorrectas.", result.Errors);
        _mockSessionContext.Verify(s => s.SetUser(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Execute_WhenPasswordDoesNotMatch_ShouldReturnFailure()
    {
        // Arrange
        string realHash = PasswordHasher.Hash("ClaveCorrecta");
        var query = new UserLoginQueryDto("carlos", "ClaveEquivocada");
        var storedUser = new AuthUserDto(1, "carlos", realHash, "PC-OFICINA", "ADMIN");

        _mockAuthRepository.Setup(r => r.Find(query)).Returns(storedUser);

        // Act
        var result = _loginService.Execute(query);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Credenciales incorrectas.", result.Errors);
        _mockSessionContext.Verify(s => s.SetUser(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Execute_WhenMachineNameDoesNotMatch_ShouldReturnFailure()
    {
        // Arrange
        string plainPassword = "MiPasswordSegura123";
        string hashedPassword = PasswordHasher.Hash(plainPassword);
        var query = new UserLoginQueryDto("carlos", plainPassword);
        var storedUser = new AuthUserDto(42, "carlos", hashedPassword, "PC-OFICINA", "ADMIN");

        _mockEnvironmentContext.Setup(e => e.GetMachineIdentity()).Returns("PC-MALAGA");
        _mockAuthRepository.Setup(r => r.Find(query)).Returns(storedUser);

        // Act
        var result = _loginService.Execute(query);

        // Assert
        Assert.False(result.IsSuccess);
        Assert.Contains("Credenciales incorrectas.", result.Errors);
        _mockSessionContext.Verify(s => s.SetUser(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public void Execute_WithValidCredentials_ShouldReturnSuccessAndSetUserInSessionContext()
    {
        // Arrange
        string plainPassword = "MiPasswordSegura123";
        string hashedPassword = PasswordHasher.Hash(plainPassword);
        var query = new UserLoginQueryDto("carlos", plainPassword);
        var storedUser = new AuthUserDto(42, "carlos", hashedPassword, "PC-MALAGA", "ADMIN");

        _mockEnvironmentContext.Setup(e => e.GetMachineIdentity()).Returns("PC-MALAGA");
        _mockAuthRepository.Setup(r => r.Find(query)).Returns(storedUser);

        // Act
        var result = _loginService.Execute(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Errors);
        _mockSessionContext.Verify(s => s.SetUser(42, "carlos", "PC-MALAGA", "ADMIN"), Times.Once);
    }
}
