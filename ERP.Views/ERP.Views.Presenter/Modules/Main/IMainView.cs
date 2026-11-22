using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ERP.Views.Presenter.Modules.Main;

public interface IMainView
{
    // Eventos que dispara FrmMain
    event EventHandler<string> OpenModuleRequested;   // Ej: "USERS", "DASHBOARD"
    event EventHandler<string> ActivateModuleRequested; // Al pulsar una pestaña superior
    event EventHandler CloseActiveModuleRequested;    // Al pulsar la 'X' del módulo
    event EventHandler CloseApplicationRequested;

    // Órdenes visuales hacia FrmMain (sin depender de WinForms)
    void AddModuleView(string moduleKey, string tabTitle, object viewControl);
    void ShowModuleView(string moduleKey);
    void RemoveModuleView(string moduleKey);
    void UpdateHeader(string module, string subWindow = "");
    bool ConfirmAction(string message, string title);
    void CloseMainForm();
}

