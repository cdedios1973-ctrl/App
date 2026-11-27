using System;
using System.Collections.Generic;

namespace ERP.Views.Presenter.Modules.Main;

public interface IMainView
{
    event EventHandler<string> OpenModuleRequested;
    event EventHandler<string> CloseModuleRequested;
    event EventHandler DashboardRequested;
    event EventHandler CloseApplicationRequested;

    void UpdateNavigationButtons(IReadOnlyList<string> openedModules);
    void ShowDashboard();
    bool CloseFormConfirmation(string message, string title);
    void CloseMainForm();

}