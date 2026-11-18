using System;
using System.Threading.Tasks;

using ERP.Views.WinForms.UI.Views.Main;
using ERP.Views.WinForms.UI.Views.Telemetry;

namespace ERP.Views.WinForms.UI
{
    internal class ERPManager : ApplicationContext
    {
        public ERPManager() 
        {
            this.ShowSystemMonitor();
        }

        private void ShowSystemMonitor()
        {
            var monitor = new FrmSystemMonitor();
            monitor.FormClosed += (s, args) =>
            {
                if (monitor.VerifyInstallation)
                    this.ShowLogin();
                else
                    ExitThread();
            };
            monitor.Show();
        }

        private void ShowLogin()
        {
            var login = new FrmLoginService();
            login.FormClosed += (s, args) =>
            {
                if (login.LoginSuccess)
                    this.ShowMain();
                else
                    ExitThread();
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
