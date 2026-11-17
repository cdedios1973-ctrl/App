using System;

namespace ERP.Domain.Events;

public interface IAppMessageHandler
{
    // 1. El evento al que se suscribirá tu Monitor (TelemetryPresenter)
    event EventHandler<UpdateStatusEventArgs>? UpdateStatus;

    // 2. El método que llamarán tus servicios (SqLiteDbInstaller, etc.) para enviar mensajes
    void updateStatus(string sender, string message, string status, bool confirmation = false);
}
