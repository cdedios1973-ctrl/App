using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows.Forms;
using ERP.Views.Presenter.Modules.Login;
using ERP.Views.Presenter.Modules.Main;
using ERP.Views.Presenter.Modules.SystemMonitor;
using ERP.Views.Presenter.Modules.Users;
using ERP.Views.Presenter.Modules.Rol;
using ERP.Views.Presenter.Modules.Quote;
using ERP.Views.WinForms.UI.Views.Main;
using ERP.Views.WinForms.UI.Views.Modules.Users;
using ERP.Views.WinForms.UI.Views.Modules.Rol;
using ERP.Views.WinForms.UI.Views.Modules.Quote;
using ERP.Views.WinForms.UI.Views.SystemMonitor;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Views.WinForms.UI;

internal class ErpManager : ApplicationContext
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Dictionary<string, IServiceScope> _moduleScopes = new();

    public ErpManager(IServiceProvider serviceProvider)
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
        
        frmMain.IsMdiContainer = true;

        principalPresenter.OpenModuleRequested += (s, moduleKey) => ModuleActivate(moduleKey, principalPresenter, frmMain);
        principalPresenter.ActivateModuleRequested += (s, moduleKey) => ModuleFocus(moduleKey, frmMain);
        principalPresenter.CloseModuleRequested += (s, moduleKey) => ModuleClose(moduleKey, frmMain);
        principalPresenter.MinimizeAllModulesRequested += (s, e) =>
        {
            foreach (var child in frmMain.MdiChildren)
                child.WindowState = FormWindowState.Minimized;
        };

        frmMain.FormClosed += (s, args) =>
        {
            DisposeAllModules();
            scope.Dispose();
            ExitThread();
        };
        frmMain.Show();
    }

    private void ModuleActivate(string moduleKey, MainPresenter presenter, FrmMain main)
    {
        if (presenter == null || _moduleScopes.ContainsKey(moduleKey))
            return;

        var moduleScope = _serviceProvider.CreateScope();
        try
        {
            var sp = moduleScope.ServiceProvider;
            Form moduleForm;

            switch (moduleKey)
            {
                case "USERS":
                    moduleForm = sp.GetRequiredService<FrmUsers>();
                    _ = sp.GetRequiredService<UsersPresenter>();
                    break;
                case "ROLES":
                    moduleForm = sp.GetRequiredService<FrmRoles>();
                    _ = sp.GetRequiredService<RolPresenter>();
                    break;
                case "QUOTES":
                    moduleForm = sp.GetRequiredService<FrmQuote>();
                    _ = sp.GetRequiredService<QuotePresenter>();
                    break;
                default:
                    throw new NotSupportedException($"Módulo no registrado: {moduleKey}");
            }

            // Vinculación MDI y limpieza automática de Scope al cerrar la ventana
            moduleForm.Tag = moduleKey;
            moduleForm.MdiParent = main;
            moduleForm.FormClosed += (s, e) =>
            {
                ModuleDispose(moduleKey);
                presenter.NotifyModuleClosed(moduleKey);
            };
            _moduleScopes[moduleKey] = moduleScope;
            moduleForm.Show();
        }
        catch
        {
            moduleScope.Dispose();
            throw;
        }
    }

    private static void ModuleFocus(string moduleKey, FrmMain main)
    {
        var moduleOpen = main.MdiChildren.FirstOrDefault(f => f.Tag?.ToString() == moduleKey);
        if (moduleOpen != null)
        {
            if (moduleOpen.WindowState == FormWindowState.Minimized)
                moduleOpen.WindowState = FormWindowState.Normal;
            moduleOpen.Activate();
        }
    }

    private static void ModuleClose(string moduleKey, FrmMain main)
    {
        var moduleOpen = main.MdiChildren.FirstOrDefault(f => f.Tag?.ToString() == moduleKey);
        moduleOpen?.Close();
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
