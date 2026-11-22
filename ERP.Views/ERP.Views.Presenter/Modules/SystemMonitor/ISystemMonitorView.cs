using System;

namespace ERP.Views.Presenter.Modules.SystemMonitor;

public interface ISystemMonitorView
{
    // Eventos Vista -> Presenter
    event EventHandler? CloseButtonClick;
    event EventHandler<string>? CommandKeyPress;
    event EventHandler? ViewClosed;

    // Metodos semanticos: Presenter -> Vista
    void ShowMessage(string message);

    bool CloseFormConfirmation(string message, string title);

    void CloseForm();

}
