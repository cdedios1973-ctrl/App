using System;

namespace ERP.Domain.Events;

public interface IAppStatusNotifier
{
    // 1. Evento al que se suscribe Monitor (TelemetryPresenter)
    event EventHandler<StatusNotifiedEventArgs>? StatusNotified;

    // 2. Metodo que llaman los servicios para enviar mensajes
    public void NotifyStatus(string sender, string message, string status, bool confirmation = false);
}
