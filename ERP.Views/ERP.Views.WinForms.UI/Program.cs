using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;

//using ERP.Infrastructure.Services.Files; // <-
using ERP.Domain.Entity.AppConfig; // <-
//using ERP.Domain.Events;
using ERP.Domain.Interfaces.Files;
using ERP.Infrastructure.Common.Start;
using ERP.Views.Presenter.Interfaces;
using ERP.Views.Presenter.Login;
using ERP.Views.Presenter.Telemetry;
using ERP.Views.WinForms.UI.Views.Main;
using ERP.Views.WinForms.UI.Views.Telemetry;
//using ERP.Domain.Interfaces.Config;
//using ERP.Application.Services;
//using ERP.Application.Interfaces.Persistence;
//using ERP.Application.Interfaces.LoginService;
//using ERP.Application.Interfaces.LoginService;
//using ERP.Infrastructure.Sqlite;
//using ERP.Infrastructure.Config;
//using ERP.Infrastructure.Common.Security;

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

            // Common registra conexión, repositorios, ILoginService
            new ApplicationStart(services).Initialize();

            // Registrar componentes de la interfaz de usuario
            // Registrar el formulario 'FrmLoginService' como Singleton y enlazar la interfaz ILoginView para que apunte a esa MISMA instancia:
            services.AddTransient<LoginPresenter>();
            services.AddSingleton<FrmLoginService>();
            services.AddSingleton<ILoginView>(provider => provider.GetRequiredService<FrmLoginService>());

            // Registrar el formulario 'FrmTelemetryService' como Singleton y enlazar la interfaz ILoginView para que apunte a esa MISMA instancia:
            services.AddSingleton<FrmTelemetryService>();
            services.AddSingleton<TelemetryPresenter>();
            services.AddSingleton<ITelemetryView>(provider => provider.GetRequiredService<FrmTelemetryService>());

            // Registrar el 'Formulario principal' para cuando pase el Login
            services.AddSingleton<FrmERPMain>();

            // --> Construir el proveedor <--
            var serviceProvider = services.BuildServiceProvider();

            // Main vuelve a ser síncrono normal: static void Main()
            var context = new ApplicationContext();

            _ = StartMonitorAsync(serviceProvider, context);

            // Arranca el motor de Windows Forms
            System.Windows.Forms.Application.Run(context);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error crítico al iniciar la aplicación:\n{ex.Message}",
                "Error de sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static async Task StartMonitorAsync(IServiceProvider serviceProvider, ApplicationContext context)
    {
        try
        {
            var filePath = serviceProvider.GetRequiredService<IFilePathResolver>();
            var fileChecker = serviceProvider.GetRequiredService<IFileSystemChecker>();
            var dbConfig = serviceProvider.GetRequiredService<IDatabaseConfig>();
            
            string file = filePath.ResolveFilePath(dbConfig.LocalDatabasePath, dbConfig.DatabaseName);
            bool exist = fileChecker.FileExists(file);

            var frmTelemetry = serviceProvider.GetRequiredService<FrmTelemetryService>();
            var telemetryPresenter = serviceProvider.GetRequiredService<TelemetryPresenter>();
            telemetryPresenter.Initialize(exist);
            frmTelemetry.Show();

            if (!exist)
            {
                bool appReady = await telemetryPresenter.ApplicationIsReady();
                if (!appReady)
                {
                    System.Windows.Forms.Application.Exit();
                    return;
                }
            }

            var frmLogin = serviceProvider.GetRequiredService<FrmLoginService>();
            var loginPresenter = serviceProvider.GetRequiredService<LoginPresenter>();

            if (frmLogin.ShowDialog() == DialogResult.OK)
            {
                var frmMain = serviceProvider.GetRequiredService<FrmERPMain>();
                context.MainForm = frmMain;
                frmMain.Show();
            }
            else
                System.Windows.Forms.Application.Exit();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error crítico al iniciar:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Environment.Exit(1);
        }
    }
}
