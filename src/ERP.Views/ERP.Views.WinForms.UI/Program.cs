using System;
using System.Windows.Forms;

using ERP.Infrastructure.Common.Start;
using ERP.Views.Presenter.Modules.Login;
using ERP.Views.Presenter.Modules.Main;
using ERP.Views.Presenter.Modules.SystemMonitor;
using ERP.Views.Presenter.Modules.Users;
using ERP.Views.Presenter.Modules.Rol;
using ERP.Views.Presenter.Modules.Quote;
using ERP.Views.Presenter.Modules.Nas;
using ERP.Views.WinForms.UI.Views.Main;
using ERP.Views.WinForms.UI.Views.Modules.Users;
using ERP.Views.WinForms.UI.Views.Modules.Rol;
using ERP.Views.WinForms.UI.Views.Modules.Quote;
using ERP.Views.WinForms.UI.Views.SystemMonitor;
using Microsoft.Extensions.DependencyInjection;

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
            
            services.AddInfrastructure();

            // Formulario : Login
            services.AddScoped<FrmLoginService>();
            services.AddScoped<ILoginServiceView>(provider => provider.GetRequiredService<FrmLoginService>());
            services.AddTransient<LoginServicePresenter>();

            // Formulario : Monitor del sistema
            services.AddScoped<FrmSystemMonitor>();
            services.AddScoped<ISystemMonitorView>(provider => provider.GetRequiredService<FrmSystemMonitor>());
            services.AddTransient<SystemMonitorPresenter>();

            // Formulario : Mantenimiento de Usuario
            services.AddScoped<FrmUsers>();
            services.AddScoped<IUsersView>(provider => provider.GetRequiredService<FrmUsers>());
            services.AddScoped<INasModuleView>(provider => provider.GetRequiredService<FrmUsers>()); // <--
            services.AddTransient<UsersPresenter>();

            // Formulario : Mantenimiento de Roles
            services.AddScoped<FrmRoles>();
            services.AddScoped<IRolView>(provider => provider.GetRequiredService<FrmRoles>());
            services.AddTransient<RolPresenter>();

            // Formulario : Mantenimiento de Presupuestos
            services.AddScoped<FrmQuote>();
            services.AddScoped<IQuoteView>(provider => provider.GetRequiredService<FrmQuote>());
            services.AddTransient<QuotePresenter>();

            // Formulario : Principal
            services.AddScoped<FrmMain>();
            services.AddScoped<IMainView>(provider => provider.GetRequiredService<FrmMain>());
            services.AddScoped<MainPresenter>();

            // Construir el proveedor
            var serviceProvider = services.BuildServiceProvider();

            // Arranca el motor de Windows Forms
            System.Windows.Forms.Application.Run(new ErpManager(serviceProvider));
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error crítico al iniciar la aplicación:\n{ex.Message}",
                "Error de sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}