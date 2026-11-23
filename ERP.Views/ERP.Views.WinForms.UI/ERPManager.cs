using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ERP.Views.Presenter.Modules.Login;
using ERP.Views.Presenter.Modules.Main;
using ERP.Views.Presenter.Modules.SystemMonitor;
using ERP.Views.Presenter.Modules.Users;
using ERP.Views.WinForms.UI.Views.Main;
using ERP.Views.WinForms.UI.Views.SystemMonitor;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Views.WinForms.UI;

internal class ERPManager : ApplicationContext
{
    private readonly IServiceProvider _serviceProvider;

    // Diccionario para controlar el ciclo de vida (Scope) de cada UserControl abierto
    private readonly Dictionary<string, IServiceScope> _moduleScopes = new();
    private FrmMain? _mainForm;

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
        _mainForm = scope.ServiceProvider.GetRequiredService<FrmMain>();
        var principalPresenter = scope.ServiceProvider.GetRequiredService<MainPresenter>();

        // Conectamos los eventos tipados del Presenter
        principalPresenter.OpenModuleRequested += (s, moduleKey) => ModuleShow(moduleKey);
        principalPresenter.CloseModuleRequested += (s, moduleKey) => ModuleDispose(moduleKey);

        _mainForm.FormClosed += (s, args) =>
        {
            DisposeAllModules(); // Limpiamos todos los scopes de módulos abiertos
            scope.Dispose();     // Limpiamos el scope principal
            ExitThread();
        };

        _mainForm.Show();

        // Arrancamos el módulo por defecto una vez que FrmMain y los eventos están listos
        principalPresenter.InitializeDefaultModule();
    }

    private void ModuleShow(string moduleKey)
    {
        if (_mainForm == null || _moduleScopes.ContainsKey(moduleKey))
            return;

        // 1. Creamos un Scope aislado para este módulo (UserControl + Presenter + Repositorios Scoped)
        var moduleScope = _serviceProvider.CreateScope();

        try
        {
            // 2. Resolvemos el UserControl y su Presenter
            UserControl moduleView = ResolveModuleControl(moduleKey, moduleScope.ServiceProvider);

            // 3. Guardamos el scope y le entregamos el UserControl a FrmMain
            _moduleScopes[moduleKey] = moduleScope;
            //_mainForm.AddModuleView(moduleKey, moduleView);
        }
        catch
        {
            moduleScope.Dispose();
            throw;
        }
    }

    private static UserControl ResolveModuleControl(string moduleKey, IServiceProvider sp)
    {
        return moduleKey switch
        {
            "USERS" => InitializeModule<IUsersView, UsersPresenter>(sp),
            // "DASHBOARD" => InitializeModule<IDashboardView, DashboardPresenter>(sp),
            _ => throw new NotSupportedException($"Módulo no registrado: {moduleKey}")
        };
    }

    // Helper genérico: resuelve Vista + Presenter y devuelve la Vista casteada a UserControl
    private static UserControl InitializeModule<TView, TPresenter>(IServiceProvider sp)
        where TView : notnull
        where TPresenter : notnull
    {
        var view = sp.GetRequiredService<TView>();
        _ = sp.GetRequiredService<TPresenter>(); // Se instancia y se engancha a los eventos de 'view'
        return (UserControl)view;
    }

    private void ModuleDispose(string moduleKey)
    {
        if (_moduleScopes.Remove(moduleKey, out var moduleScope))
        {
            // Destruye el UserControl, su Presenter y cualquier DbContext/Servicio Scoped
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
