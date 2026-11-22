using ERP.Views.Presenter.Modules.Login;
using ERP.Views.Presenter.Modules.Main;
using ERP.Views.Presenter.Modules.SystemMonitor;
using ERP.Views.WinForms.UI.Views.Main;
using ERP.Views.WinForms.UI.Views.SystemMonitor;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace ERP.Views.WinForms.UI;

internal class ERPManager : ApplicationContext
{
    private readonly IServiceProvider _serviceProvider;
    public ERPManager(IServiceProvider serviceProvider)
    {
        this._serviceProvider = serviceProvider;
        this.ShowSystemMonitor();
    }
    // System Startup Validator
    private void ShowSystemMonitor()
    {
        // Crear scope (Presenter + View) (instancia Transient)
        var scope = this._serviceProvider.CreateScope();
        var frmMonitor = scope.ServiceProvider.GetRequiredService<FrmSystemMonitor>();
        var monitorPresenter = scope.ServiceProvider.GetRequiredService<SystemMonitorPresenter>();

        bool checkOk = false;

        monitorPresenter.SystemCheckCompleted += (s, args) =>
        {
            checkOk = true;
            frmMonitor.Close();
            this.ShowLogin();
        };

        frmMonitor.FormClosed += (s, args) =>
        {
            scope.Dispose(); // Limpiar el scope
            if (!checkOk) ExitThread();
        };

        frmMonitor.Show();
    }
    
    // Login Service Form
    private void ShowLogin()
    {
        var scope = this._serviceProvider.CreateScope();
        var frmLogin = scope.ServiceProvider.GetRequiredService<FrmLoginService>();
        var loginPresenter = scope.ServiceProvider.GetRequiredService<LoginServicePresenter>();

        bool loginOk = false;

        loginPresenter.SystemLoginSuccess += (s, args) =>
        {
            loginOk = true;
            frmLogin.Close();
            this.ShowMain();
        };

        frmLogin.FormClosed += (s, args) =>
        {
            scope.Dispose();
            if (!loginOk) ExitThread(); // Si cierra el Login sale de la app
        };

        frmLogin.Show();
    }

    // MDI Parent
    private void ShowMain()
    {
        var scope = this._serviceProvider.CreateScope();
        var principal = scope.ServiceProvider.GetRequiredService<FrmMain>();
        //var principalPresenter = scope.ServiceProvider.GetRequiredService<MainPresenter>();

        principal.FormClosed += (s, args) =>
        {
            scope.Dispose();
            ExitThread();
        };

        principal.Show();
    }
    /*
    private void ShowMain()
    {
        var scope = this._serviceProvider.CreateScope();
        var principal = scope.ServiceProvider.GetRequiredService<FrmMain>();
        _ = scope.ServiceProvider.GetRequiredService<MainPresenter>(); // Se instancia, se suscribe a FrmMain y abre Dashboard

        principal.FormClosed += (s, args) =>
        {
            scope.Dispose(); // Ejecuta automáticamente MainPresenter.Dispose() y cierra todos los sub-scopes abiertos
            ExitThread();
        };

        principal.Show();
    }


    */


}