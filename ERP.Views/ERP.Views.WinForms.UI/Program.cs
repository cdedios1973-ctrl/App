using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;

using ERP.Infrastructure.Common.Start;
using ERP.Views.Presenter.Interfaces;
using ERP.Views.Presenter.Login;
using ERP.Views.Presenter.SystemMonitor;
using ERP.Views.WinForms.UI.Views.Main;
using ERP.Views.WinForms.UI.Views.Telemetry;
using System.Runtime.CompilerServices;

namespace ERP.Views.WinForms.UI;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Configuración de servicios, BuildServiceProvider() y Application.Run(mainForm)
        try
        {
            // --> Crear el contenedor de servicios <--
            var services = new ServiceCollection();

            new ApplicationStart(services).Initialize();

            // Formulario : Login
            services.AddScoped<FrmLoginService>();
            services.AddScoped<ILoginServiceView>(provider => provider.GetRequiredService<FrmLoginService>());
            services.AddTransient<LoginServicePresenter>();

            // Formulario : Monitor del sistema
            services.AddScoped<FrmSystemMonitor>();
            services.AddScoped<ISystemMonitorView>(provider => provider.GetRequiredService<FrmSystemMonitor>());
            services.AddTransient<SystemMonitorPresenter>();

            // TODO : falta el presenter / interfaz
            // Formulario : Principal
            services.AddTransient<FrmMain>();

            // Construir el proveedor
            var serviceProvider = services.BuildServiceProvider();

            // Arranca el motor de Windows Forms
            System.Windows.Forms.Application.Run(new ERPManager(serviceProvider));
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error crítico al iniciar la aplicación:\n{ex.Message}",
                "Error de sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
