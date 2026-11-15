using System;
using System.Collections.Generic;
using System.Linq;
using ERP.Application.Interfaces.LoginService;
using ERP.Domain.Queries;
using ERP.Views.Presenter.Interfaces;
using ERP.Views.Presenter.Login;
using Moq;
using Xunit;

namespace ERP.Application.Tests.Presenter
{
    public class LoginPresenterTests
    {
        private readonly Mock<ILoginView> _mockView;
        private readonly Mock<ILoginService> _mockLoginService;
        private readonly LoginPresenter _presenter;

        public LoginPresenterTests()
        {
            _mockView = new Mock<ILoginView>();
            _mockLoginService = new Mock<ILoginService>();
            _presenter = new LoginPresenter(_mockView.Object, _mockLoginService.Object);
        }

        [Fact]
        public void CerrarClick_ShouldCallCerrarAplicacion()
        {
            // Act
            _mockView.Raise(v => v.CerrarClick += null, EventArgs.Empty);

            // Assert
            _mockView.Verify(v => v.CerrarAplicacion(), Times.Once);
        }

        [Fact]
        public void MinimizarClick_ShouldCallMinimizarVentana()
        {
            // Act
            _mockView.Raise(v => v.MinimizarClick += null, EventArgs.Empty);

            // Assert
            _mockView.Verify(v => v.MinimizarVentana(), Times.Once);
        }

        [Fact]
        public void LoginClick_WithCredentials_ShouldCallLoginServiceWithCorrectDto()
        {
            // Arrange (Fingimos lo que el usuario escribió en los TextBox de la vista)
            _mockView.Setup(v => v.Usuario).Returns("carlos");
            _mockView.Setup(v => v.Password).Returns("secreto123");

            // Act (Simulamos el clic en Entrar)
            _mockView.Raise(v => v.LoginClick += null, EventArgs.Empty);

            // Assert (Comprobamos que el servicio recibió exactamente esos datos)
            _mockLoginService.Verify(
                s => s.Execute(It.Is<UserLoginQueryDto>(dto =>
                    dto.UserName == "carlos" && dto.Password == "secreto123")),
                Times.Once
            );
        }

        [Fact]
        public void LoginClick_WhenUnexpectedExceptionOccurs_ShouldShowErrorsOnView()
        {
            // Arrange
            _mockView.Setup(v => v.Usuario).Returns("carlos");
            _mockView.Setup(v => v.Password).Returns("secreto123");

            // Simulamos que el servicio falla con un error técnico (ej. caída de red o BD)
            _mockLoginService
                .Setup(s => s.Execute(It.IsAny<UserLoginQueryDto>()))
                .Throws(new Exception("Fallo de conexión"));

            // Act
            _mockView.Raise(v => v.LoginClick += null, EventArgs.Empty);

            // Assert
            _mockView.Verify(
                v => v.MostrarErrores(It.Is<List<string>>(lista =>
                    lista.Count == 1 && lista.First() == "Error inesperado: Fallo de conexión")),
                Times.Once
            );
        }
    }
}
