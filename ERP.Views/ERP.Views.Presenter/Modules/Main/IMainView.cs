using System;
using System.Collections.Generic;

namespace ERP.Views.Presenter.Modules.Main;

public interface IMainView
{
    // Eventos que la Vista dispara hacia el Presenter
    event EventHandler<string> OpenModuleRequested;
    event EventHandler<string> CloseModuleRequested;
    event EventHandler CloseApplicationRequested;

    // Órdenes que el Presenter le da a la Vista
    void AddModuleView(string moduleKey, object moduleView);
    void ShowModuleView(string moduleKey);
    void RemoveModuleView(string moduleKey);
    bool CloseFormConfirmation(string message, string title);
    void CloseMainForm();

}