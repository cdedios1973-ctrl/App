using System;
using System.Threading.Tasks;

using ERP.Views.WinForms.UI.Views.Main;
using ERP.Views.WinForms.UI.Views.Telemetry;
using ERP.Views.Presenter.SystemMonitor;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Views.WinForms.UI
{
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
            var frmMonitor = this._serviceProvider.GetRequiredService<FrmSystemMonitor>();
            var monitorPresenter = this._serviceProvider.GetRequiredService<SystemMonitorPresenter>();

            // Caso 1: Todo OK -> Abre el Login manteniendo el Monitor visible
            monitorPresenter.ReadyForLogin += (s, args) =>
            {
                this.ShowLogin();
            };

            // Caso 2: El usuario cerró el Monitor (F3, Escape o botón X) -> Cierra toda la app
            frmMonitor.FormClosed += (s, args) =>
            {
                ExitThread();
            };

            frmMonitor.Show();
        }

        private void ShowLogin()
        {
            var login = new FrmLoginService();
            login.FormClosed += (s, args) =>
            {
                //if (login.LoginSuccess)
                    this.ShowMain();
                //else
                //    ExitThread();
            };
            login.Show();
        }

        private void ShowMain()
        {
            var principal = new FrmMain();
            principal.FormClosed += (s, args) => ExitThread();
            principal.Show();
        }
    }
}
