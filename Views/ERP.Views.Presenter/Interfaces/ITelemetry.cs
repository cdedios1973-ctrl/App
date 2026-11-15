using System;

namespace ERP.View.Presenter.Interfaces;

public interface ITelemetry
{
    // Propiedades para leer los TextBox
    //string Usuario { get; }
    //string Password { get; }

    event EventHandler MinimizeClick;

    void ShowMessage(string message);
    void WindowMinimize();

}
