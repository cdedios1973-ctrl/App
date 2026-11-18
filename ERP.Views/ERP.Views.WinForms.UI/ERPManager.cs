using System;
using System.Threading.Tasks;

using ERP.Views.Presenter.Login;
using ERP.Views.Presenter.SystemMonitor;
using ERP.Views.WinForms.UI.Views.Main;
using ERP.Views.WinForms.UI.Views.Telemetry;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Views.WinForms.UI;

internal class ERPManager : ApplicationContext
{
    private readonly IServiceProvider _serviceProvider;
    public ERPManager(IServiceProvider serviceProvider)
    {
        this._serviceProvider = serviceProvider;
        this.ShowSystemMonitor();
    }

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
            if (!loginOk) ExitThread(); // Si cierra el Login con la X, sale de la app
        };

        frmLogin.Show();
    }

    private void ShowMain()
    {
        var scope = this._serviceProvider.CreateScope();
        var principal = scope.ServiceProvider.GetRequiredService<FrmMain>();

        principal.FormClosed += (s, args) =>
        {
            scope.Dispose();
            ExitThread();
        };

        principal.Show();
    }
}















/*
internal class ERPManager : ApplicationContext
{
    private readonly IServiceProvider _serviceProvider;

    // TODO : Lista con los formularios abiertos para controlar que nada mas haya uno abierto.
    public ERPManager(IServiceProvider serviceProvider) 
    {
        this._serviceProvider = serviceProvider;
        this.ShowSystemMonitor();
    }

    private void ShowSystemMonitor()
    {
        var frmMonitor = this._serviceProvider.GetRequiredService<FrmSystemMonitor>();
        var monitorPresenter = this._serviceProvider.GetRequiredService<SystemMonitorPresenter>();

        // Caso 1: Todo OK -> Mostrar el Login
        monitorPresenter.SystemCheckCompleted += (s, args) =>
        {
            this.ShowLogin();
        };

        // Caso 2: F3, Escape o botón X -> Cierra toda la app
        frmMonitor.FormClosed += (s, args) =>
        {
            ExitThread();
        };
        frmMonitor.Show();
    }

    private void ShowLogin()
    {
        var frmLogin = this._serviceProvider.GetRequiredService<FrmLoginService>();
        var loginPresenter = this._serviceProvider.GetRequiredService<LoginServicePresenter>();

        loginPresenter.SystemLoginSuccess += (s, args) =>
        {
            frmLogin.Close();
            this.ShowMain();
        };
        frmLogin.Show();
    }
    private void ShowMain()
    {
        var principal = new FrmMain();
        principal.FormClosed += (s, args) => ExitThread();
        principal.Show();
    }
}
*/