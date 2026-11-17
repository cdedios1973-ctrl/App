using System;

namespace ERP.Views.Presenter.Interfaces;

public interface ITelemetryView
{
    // Eventos: Vista -> a Presenter
    event EventHandler? CloseButtonClick;
    event EventHandler<string>? CommandKeyPressed;
    event EventHandler? ViewClosed;

    // Metodos: Presenter -> a Vista
    void ShowMessage(string message);
    void CloseApplication();

}
