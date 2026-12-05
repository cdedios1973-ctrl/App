using System;
using System.Collections.Generic;
using System.Linq;
using ERP.Application.Authentication.Dto;
using ERP.Application.Authentication.LoginService;
using ERP.Views.Presenter.Modules.Login;
using Moq;
using Xunit;

namespace ERP.Application.Tests.Presenter
{
    public class LoginPresenterTests
    {
        private readonly Mock<ILoginServiceView> _mockView;
        private readonly Mock<ILoginService> _mockLoginService;

        public LoginPresenterTests()
        {
            this._mockView = new Mock<ILoginServiceView>();
            this._mockLoginService = new Mock<ILoginService>();
        }

        [Fact]
        public void LoginClick_WithCredentials_ShouldCallLoginServiceWithCorrectDto()
        {
            // Arrange (Fingimos lo que el usuario escribió en los TextBox de la vista)
            this._mockView.Setup(v => v.User).Returns("carlos");
            this._mockView.Setup(v => v.Pass).Returns("secreto123");

            // Act (Simulamos el clic en Entrar)
            this._mockView.Raise(v => v.LoginButtonClick += null, EventArgs.Empty);

            // Assert (Comprobamos que el servicio recibió exactamente esos datos)
            this._mockLoginService.Verify(
                s => s.Execute(It.Is<UserLoginQueryDto>(dto =>
                    dto.UserName == "carlos" && dto.Password == "secreto123")),
                Times.Once
            );
        }

        [Fact]
        public void LoginClick_WhenUnexpectedExceptionOccurs_ShouldShowErrorsOnView()
        {
            // Arrange
            this._mockView.Setup(v => v.User).Returns("carlos");
            this._mockView.Setup(v => v.Pass).Returns("secreto123");

            // Simulamos que el servicio falla con un error técnico (ej. caída de red o BD)
            this._mockLoginService
                .Setup(s => s.Execute(It.IsAny<UserLoginQueryDto>()))
                .Throws(new Exception("Fallo de conexión"));

            // Act
            this._mockView.Raise(v => v.LoginButtonClick += null, EventArgs.Empty);

            // Assert
            this._mockView.Verify(
                v => v.DisplayErrors(It.Is<List<string>>(lista =>
                    lista.Count == 1 && lista.First() == "Error inesperado: Fallo de conexión")),
                Times.Once
            );
        }
    }
}
