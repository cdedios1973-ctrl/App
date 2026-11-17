using ERP.Application.Services.Database;
using ERP.Domain.Events;
using ERP.Views.Presenter.Interfaces;
using ERP.Views.Presenter.Telemetry;
using Moq;
using System;
using Xunit;

namespace ERP.Application.Tests.Presenter
{
    public class TelemetryPresenterTests
    {
        [Fact]
        public void CloseButtonClick_ShouldCallCloseApplication()
        {
            // Arrange (Preparar)
            var mockView = new Mock<ITelemetryView>();
            var mockView2 = new Mock<IDatabaseService>();
            var messageHandler = new AppMessageHandler();
            var presenter = new TelemetryPresenter(mockView.Object, mockView2.Object, messageHandler);

            // Act (Simulamos el clic en el botón cerrar de la vista)
            mockView.Raise(v => v.CloseButtonClick += null, EventArgs.Empty);

            // Assert (Comprobamos que el Presenter ordenó cerrar la aplicación)
            mockView.Verify(v => v.CloseApplication(), Times.Once);
        }

        [Fact]
        public void UpdateStatus_WhenTriggered_ShouldShowFormattedMessageOnView()
        {
            // Arrange
            var mockView = new Mock<ITelemetryView>();
            var mockView2 = new Mock<IDatabaseService>();
            var messageHandler = new AppMessageHandler();
            var presenter = new TelemetryPresenter(mockView.Object, mockView2.Object, messageHandler);

            string sender = "Database";
            string message = "Connected";
            string status = "OK";

            // Act (Llamamos al método real de AppMessageHandler)
            messageHandler.updateStatus(sender, message, status);

            // Assert (Verificamos el formato exacto sin depender del milisegundo exacto de DateTime.Now)
            mockView.Verify(
                v => v.ShowMessage(It.Is<string>(s =>
                    s.StartsWith("[") &&
                    s.EndsWith($"] {sender} {message} : [{status}]")
                )),
                Times.Once
            );
        }
    }
}