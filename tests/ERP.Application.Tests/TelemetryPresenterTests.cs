using ERP.Application.Services.Database;
using ERP.Domain.Events;
using ERP.Views.Presenter.Interfaces;
using ERP.Views.Presenter.Telemetry;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace ERP.Application.Tests.Presenter
{
    public class TelemetryPresenterTests
    {
        [Fact]
        public void CloseButtonClick_ShouldCloseViewAndSetAppNotReady()
        {
            // Arrange (Preparar)
            var mockView = new Mock<ISystemMonitorView>();
            var mockDatabase = new Mock<IDatabaseService>();
            var statusNotifier = new AppStatusNotifier();
            var presenter = new SystemMonitorPresenter(mockView.Object, mockDatabase.Object, statusNotifier);

            // Obtenemos la tarea que monitorea si la aplicación está lista
            Task<bool> appIsReadyTask = presenter.ApplicationIsReady();

            // Simulamos que cuando el presenter le pregunte a la vista si confirma la salida, el usuario responde que SÍ (true)
            mockView.Setup(v => v.SolicitarConfirmacion("¿Seguro que desea finalizar la aplicación?", "Finalizar"))
                    .Returns(true);

            // Act (Simulamos el clic en el botón cerrar levantando el evento de la vista)
            mockView.Raise(v => v.CloseButtonClick += null, EventArgs.Empty);

            // Assert (Verificaciones)
            // 1. Verificamos que el presenter le ordenó a la vista ejecutar el método Cerrar() exactamente 1 vez
            mockView.Verify(v => v.Cerrar(), Times.Once);

            // 2. Verificamos que la tarea se resolvió devolviendo 'false' (la app no debe continuar al Login)
            Assert.True(appIsReadyTask.IsCompleted);
            Assert.False(appIsReadyTask.Result);
        }

        [Fact]
        public void UpdateStatus_WhenTriggered_ShouldShowFormattedMessageOnView()
        {
            // Arrange
            var mockView = new Mock<ISystemMonitorView>();
            var mockDatabase = new Mock<IDatabaseService>();
            var statusNotifier = new AppStatusNotifier();
            var presenter = new SystemMonitorPresenter(mockView.Object, mockDatabase.Object, statusNotifier);

            string sender = "Database";
            string message = "Connected";
            string status = "OK";

            // Act (Llamar al metodo real de AppStatusNotifier)
            statusNotifier.NotifyStatus(sender, message, status);

            // Assert (Verificamos el formato exacto sin depender del milisegundo exacto de DateTime.Now)
            mockView.Verify(
                v => v.ShowMessage(It.Is<string>(s =>
                    s.StartsWith("[") &&
                    s.EndsWith($"] {sender} {message} : [{status}]")
                )),
                Times.Once
            );
        }

        [Fact]
        public void CommandKeyPressed_WhenF3PressedAndConfirmed_ShouldCloseViewAndSetAppNotReady()
        {
            // 1. ARRANGE (Preparación)
            var mockView = new Mock<ISystemMonitorView>();
            var mockDatabase = new Mock<IDatabaseService>();
            var statusNotifier = new AppStatusNotifier();
            var presenter = new SystemMonitorPresenter(mockView.Object, mockDatabase.Object, statusNotifier);

            Task<bool> appIsReadyTask = presenter.ApplicationIsReady();

            // Configuramos el Mock: Cuando se llame a SolicitarConfirmacion, simulamos que responde SÍ (true)
            mockView.Setup(v => v.SolicitarConfirmacion("¿Seguro que desea finalizar la aplicación?", "Finalizar"))
                    .Returns(true);

            // 2. ACT (Acción)
            // Simulamos que la vista capturó la tecla F3 física y disparó el evento CommandKeyPressed enviando "F3"
            mockView.Raise(v => v.CommandKeyPressed += null, mockView.Object, "F3");

            // 3. ASSERT (Verificación)
            // Verificamos que el Presenter llamó al método Cerrar() de la vista
            mockView.Verify(v => v.Cerrar(), Times.Once);

            // Verificamos que la aplicación detiene su inicio avisando al Main (devuelve false)
            Assert.True(appIsReadyTask.IsCompleted);
            Assert.False(appIsReadyTask.Result);
        }
    }
}
