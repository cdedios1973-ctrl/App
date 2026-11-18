using System;

namespace ERP.Views.Presenter.Interfaces;

public interface ISystemMonitorView
{
    // Eventos Vista -> Presenter
    event EventHandler? CloseButtonClick;
    event EventHandler<string>? CommandKeyPress;
    //event EventHandler? ViewClosed;
    //public event EventHandler<string> VerifyInstallation;

    // Metodos semanticos: Presenter -> Vista
    void ShowMessage(string message);

    void CommandKeyPressed(string keyPressed);

    bool CloseFormConfirmation(string message, string title);

    void CloseFormInstance();

}
