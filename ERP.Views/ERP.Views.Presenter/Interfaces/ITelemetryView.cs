using System;

namespace ERP.Views.Presenter.Interfaces;

public interface ITelemetryView
{
    // Eventos: la Vista avisa al Presenter
    event EventHandler? CloseButtonClick;
    event EventHandler<string>? CommandKeyPressed;

    // Métodos: el Presenter ordena a la Vista
    void ShowMessage(string message);
    void CloseApplication();

}
