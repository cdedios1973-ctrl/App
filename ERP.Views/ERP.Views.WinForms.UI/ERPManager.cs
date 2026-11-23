using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ERP.Views.Presenter.Modules.Login;
using ERP.Views.Presenter.Modules.Main;
using ERP.Views.Presenter.Modules.SystemMonitor;
using ERP.Views.Presenter.Modules.Users;
using ERP.Views.WinForms.UI.Controls.Entity;
using ERP.Views.WinForms.UI.Views.Main;
using ERP.Views.WinForms.UI.Views.SystemMonitor;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Views.WinForms.UI;

internal class ERPManager : ApplicationContext
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Dictionary<string, IServiceScope> _moduleScopes = new();
    //private FrmMain? _mainForm;

    public ERPManager(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
        ShowSystemMonitor();
    }

    // System Startup Validator
    private void ShowSystemMonitor()
    {
        var scope = _serviceProvider.CreateScope();
        var frmMonitor = scope.ServiceProvider.GetRequiredService<FrmSystemMonitor>();
        var monitorPresenter = scope.ServiceProvider.GetRequiredService<SystemMonitorPresenter>();

        bool checkOk = false;

        monitorPresenter.SystemCheckCompleted += (s, args) =>
        {
            checkOk = true;
            frmMonitor.Close();
            ShowLogin();
        };

        frmMonitor.FormClosed += (s, args) =>
        {
            scope.Dispose();
            if (!checkOk) ExitThread();
        };

        frmMonitor.Show();
    }

    // Login Service Form
    private void ShowLogin()
    {
        var scope = _serviceProvider.CreateScope();
        var frmLogin = scope.ServiceProvider.GetRequiredService<FrmLoginService>();
        var loginPresenter = scope.ServiceProvider.GetRequiredService<LoginServicePresenter>();

        bool loginOk = false;

        loginPresenter.SystemLoginSuccess += (s, args) =>
        {
            loginOk = true;
            frmLogin.Close();
            ShowMain();
        };

        frmLogin.FormClosed += (s, args) =>
        {
            scope.Dispose();
            if (!loginOk) ExitThread();
        };

        frmLogin.Show();
    }

    // MDI Parent
    private void ShowMain()
    {
        var scope = _serviceProvider.CreateScope();
        var frmMain = scope.ServiceProvider.GetRequiredService<FrmMain>();
        var principalPresenter = scope.ServiceProvider.GetRequiredService<MainPresenter>();

        principalPresenter.OpenModuleRequested += (s, moduleKey) => ModuleShow(moduleKey, principalPresenter);
        principalPresenter.CloseModuleRequested += (s, moduleKey) => ModuleDispose(moduleKey);

        frmMain.FormClosed += (s, args) =>
        {
            DisposeAllModules();
            scope.Dispose();
            ExitThread();
        };

        frmMain.Show();
        principalPresenter.InitializeDefaultModule();
    
    }

    private void ModuleShow(string moduleKey, MainPresenter presenter)
    {
        if (presenter == null || _moduleScopes.ContainsKey(moduleKey))
            return;

        // 1. Creamos un Scope aislado para este módulo (UserControl + Presenter + Repositorios Scoped)
        var moduleScope = _serviceProvider.CreateScope();
        try
        {
            // 2. Resolvemos el UserControl y su Presenter
            UserControl moduleView = ResolveModuleControl(moduleKey, moduleScope.ServiceProvider);

            // 3. Guardamos el scope y le entregamos el UserControl a FrmMain
            _moduleScopes[moduleKey] = moduleScope;
            presenter.AddModuleView(moduleKey, moduleView);
        }
        catch
        {
            moduleScope.Dispose();
            throw;
        }
    }

    private static UserControl ResolveModuleControl(string moduleKey, IServiceProvider sp)
    {
        switch (moduleKey)
        {
            case "USERS":
                var usersView = sp.GetRequiredService<ucUsersList>(); // O el nombre de tu UserControl
                _ = sp.GetRequiredService<UsersPresenter>();
                return usersView;
            case "DASHBOARD":
                // var dashView = sp.GetRequiredService<UcDashboard>();
                // _ = sp.GetRequiredService<DashboardPresenter>();
                // return dashView;
                return new UserControl(); // Placeholder temporal para que arranque

            default:
                throw new NotSupportedException($"Módulo no registrado: {moduleKey}");
        }
    }

    private void ModuleDispose(string moduleKey)
    {
        if (_moduleScopes.Remove(moduleKey, out var moduleScope))
        {
            moduleScope.Dispose();
        }
    }

    private void DisposeAllModules()
    {
        foreach (var scope in _moduleScopes.Values)
        {
            scope.Dispose();
        }
        _moduleScopes.Clear();
    }
}
