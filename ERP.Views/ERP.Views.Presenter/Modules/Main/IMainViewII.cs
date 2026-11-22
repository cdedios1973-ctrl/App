using System;
using System.Collections.Generic;

namespace ERP.Views.Presenter.Main;

public interface IMainViewII
{
    // Eventos que la Vista dispara hacia el Presenter
    event EventHandler OnLoadView;
    event EventHandler<string> OnModuleRequested;
    event EventHandler<string> OnModuleClosed;
    event EventHandler OnCloseAppRequested;

    // Órdenes que el Presenter le da a la Vista
    void ShowView(string moduleKey, string tituloPestana);
    void CloseView(string moduleKey);
    void RefreshHeader(string modulo, string subVentana = "");
    bool CloseFormConfirmation(string message, string title);
    void CloseForm();

}

