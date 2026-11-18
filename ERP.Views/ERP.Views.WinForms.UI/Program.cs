using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;

using ERP.Domain.Entity.AppConfig; // <-
using ERP.Domain.Interfaces.Files;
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
            services.AddTransient<LoginPresenter>();
            services.AddSingleton<FrmLoginService>();
            services.AddSingleton<ILoginView>(provider => provider.GetRequiredService<FrmLoginService>());

            // Formulario : Monitor del sistema
            services.AddSingleton<FrmSystemMonitor>();
            services.AddSingleton<SystemMonitorPresenter>();
            services.AddSingleton<ISystemMonitorView>(provider => provider.GetRequiredService<FrmSystemMonitor>());

            // TODO : falta el presenter / interfaz
            // Formulario : Formulario principal de la aplicacion
            services.AddSingleton<FrmMain>();

            // Construir el proveedor
            var serviceProvider = services.BuildServiceProvider();

            // Main vuelve a ser síncrono normal: static void Main()
            //var context = new ApplicationContext();

            //_ = StartMonitorAsync(serviceProvider, context);

            // Arranca el motor de Windows Forms
            System.Windows.Forms.Application.Run(new ERPManager(serviceProvider));
            //System.Windows.Forms.Application.Run(context);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error crítico al iniciar la aplicación:\n{ex.Message}",
                "Error de sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static string GetDatabasePath(IServiceProvider serviceProvider)
    {
        var filePath = serviceProvider.GetRequiredService<IFilePathResolver>();
        var fileChecker = serviceProvider.GetRequiredService<IFileSystemChecker>();
        var dbConfig = serviceProvider.GetRequiredService<IDatabaseConfig>();
        return filePath.ResolveFilePath(dbConfig.LocalDatabasePath, dbConfig.DatabaseName);
    }

    /*
    private static async Task StartMonitorAsync(IServiceProvider serviceProvider, ApplicationContext context)
    {
        try
        {
            var filePath = serviceProvider.GetRequiredService<IFilePathResolver>();
            var fileChecker = serviceProvider.GetRequiredService<IFileSystemChecker>();
            var dbConfig = serviceProvider.GetRequiredService<IDatabaseConfig>();
            string file = filePath.ResolveFilePath(dbConfig.LocalDatabasePath, dbConfig.DatabaseName);
            
            // Mover este a la ventana
            bool exist = fileChecker.FileExists(file);

            var frmTelemetry = serviceProvider.GetRequiredService<FrmSystemMonitor>();
            var telemetryPresenter = serviceProvider.GetRequiredService<SystemMonitorPresenter>();
            //telemetryPresenter.Initialize(exist);
            frmTelemetry.Show();

            //if (!exist)
            //{
                bool appReady = await telemetryPresenter.ApplicationIsReady();
                if (!appReady)
                {
                    System.Windows.Forms.Application.Exit();
                    return;
                }
            //}

            var frmLogin = serviceProvider.GetRequiredService<FrmLoginService>();
            var loginPresenter = serviceProvider.GetRequiredService<LoginPresenter>();

            if (frmLogin.ShowDialog() == DialogResult.OK)
            {
                var frmMain = serviceProvider.GetRequiredService<FrmMain>();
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
    */
}
