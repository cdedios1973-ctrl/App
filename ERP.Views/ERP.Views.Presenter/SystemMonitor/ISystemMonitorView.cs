using System;

namespace ERP.Views.Presenter.Interfaces;

public interface ISystemMonitorView
{
    // Eventos Vista -> Presenter
    event EventHandler? CloseButtonClick;
    event EventHandler<string>? CommandKeyPressed;
    event EventHandler? ViewClosed;

    // Metodos semanticos: Presenter -> Vista
    void ShowMessage(string message);
    bool SolicitarConfirmacion(string mensaje, string titulo);
    //void Ocultar();
    void Cerrar();

}
