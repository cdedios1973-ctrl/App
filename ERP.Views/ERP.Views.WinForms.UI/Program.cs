using System;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;

//using ERP.Infrastructure.Services.Files; // <-
using ERP.Domain.Entity.AppConfig; // <-
using ERP.Domain.Events;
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

            // Common registra la conexión, repositorios y el ILoginService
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
            using var serviceProvider = services.BuildServiceProvider();

            var messageHandler = serviceProvider.GetRequiredService<AppMessageHandler>();


            // En Program.cs (Main vuelve a ser síncrono normal: static void Main())
            var context = new ApplicationContext();

            // Lanzamos el flujo asíncrono ya con el bucle de mensajes preparado
            _ = IniciarFlujoAplicacionAsync(serviceProvider, context);

            // Arranca el motor de Windows Forms inmediatamente (nunca se congela)
            System.Windows.Forms.Application.Run(context);


            /*
            // Comprobacion de Existencia de base de datos y archivos necesarios.
            var fileChecker = serviceProvider.GetRequiredService<IFileSystemChecker>();
            var dbConfig = serviceProvider.GetRequiredService<IDatabaseConfig>();
            bool exist = fileChecker.FileExists(dbConfig.LocalDatabasePath, dbConfig.DatabaseName);


            // Instanciar el 'Monitor de sistema'
            var frmTelemetry = serviceProvider.GetRequiredService<FrmTelemetryService>();
            var telemetryPresenter = serviceProvider.GetRequiredService<TelemetryPresenter>();
            telemetryPresenter.Initialize(exist);
            frmTelemetry.Show();

            if (!exist)
            {
                bool appReady = await telemetryPresenter.ApplicationIsReady();
                if (!appReady) return;
            }

            // Instanciar el 'Sistema de Login'
            var frmLogin = serviceProvider.GetRequiredService<FrmLoginService>();
            var loginPresenter = serviceProvider.GetRequiredService<LoginPresenter>();

            if (frmLogin.ShowDialog() == DialogResult.OK)
            {

                // Arrancar la aplicación
                var frmMain = serviceProvider.GetRequiredService<FrmERPMain>();
                // var mainPresenter = serviceProvider.GetRequiredService<MainPresenter>();
                System.Windows.Forms.Application.Run(frmMain);
            }
            */

        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error crítico al iniciar la aplicación:\n{ex.Message}",
                "Error de sistema", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static async Task IniciarFlujoAplicacionAsync(IServiceProvider serviceProvider, ApplicationContext context)
    {
        try
        {
            var fileChecker = serviceProvider.GetRequiredService<IFileSystemChecker>();
            var dbConfig = serviceProvider.GetRequiredService<IDatabaseConfig>();
            bool exist = fileChecker.FileExists(dbConfig.LocalDatabasePath, dbConfig.DatabaseName);

            // 1. Mostrar Monitor de Sistema vivo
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

            // 2. Abrir Login modal
            var frmLogin = serviceProvider.GetRequiredService<FrmLoginService>();
            var loginPresenter = serviceProvider.GetRequiredService<LoginPresenter>();

            if (frmLogin.ShowDialog() == DialogResult.OK)
            {
                // 3. Asignar el formulario principal al contexto y mostrarlo
                var frmMain = serviceProvider.GetRequiredService<FrmERPMain>();
                context.MainForm = frmMain;
                frmMain.Show();
            }
            else
            {
                System.Windows.Forms.Application.Exit();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error crítico al iniciar:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            System.Windows.Forms.Application.Exit();
        }
    }


    /*
        frmTelemetry.Show();
        // 5 Verificar que la base de datos existe
        var fileChecker = serviceProvider.GetRequiredService<IFileSystemChecker>();
        var dbConfig = serviceProvider.GetRequiredService<IDatabaseConfig>();
        if (!fileChecker.FileExists(dbConfig.LocalDatabasePath, dbConfig.DatabaseName))
        {
            // TODO : para sqlite installer <-

            // Servicio de creación/migración de SQLite
            // dbInitializer.InitializeDatabase(); // -> servicio de creacion....

            messageHandler.updateStatus("Config  :", $"DBFind Error: No se encuentra: {dbConfig.DatabaseName}", "ERROR");
            messageHandler.updateStatus("Options :", $"  [F2] Instalar base de datos    [F3] Salir", "");
            // TODO : Añadir panel con opciones

            messageHandler.updateStatus("SETUP", "Creando archivo SQLite...", "OK");
            Thread.Sleep(600);
            messageHandler.updateStatus("SQLite", "Generando tabla Usuarios...", "OK");
            Thread.Sleep(700);
            messageHandler.updateStatus("SQLite", "Generando tabla Configuracion...", "OK");
            Thread.Sleep(500);
            messageHandler.updateStatus("SEED", "Creando usuario ADMIN por defecto...", "OK");
            Thread.Sleep(600);
            messageHandler.updateStatus("SETUP", "Base de datos lista.", "DONE", confirmation: true);
        }
        // 6. Arrancar la aplicación
        var mainForm = serviceProvider.GetRequiredService<FrmLoginService>();
        // Al pedir el Presenter, inyectará automáticamente el mismo 'mainForm'
        var loginPresenter = serviceProvider.GetRequiredService<LoginPresenter>();
        System.Windows.Forms.Application.Run(mainForm);
        */




    /*
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // 1. Crear el contenedor de servicios
        var services = new ServiceCollection();

        // 2. Registrar los componentes: INFRAESTRUCTURA: Necesaria para que los repositorios sepan dónde está la DB
        // services.AddSingleton<IConnectionStringService, ImplementacionConnectionStringService>();
        // PERSISTENCIA (Infrastructure) -> Mantenemos Scoped/Singleton para reutilizar conexiones
        services.AddScoped<IAuthUserReadRepository, SqliteAuthUserRepository>();
        services.AddScoped<IUserWriteRepository, SqliteUserWriteRepository>();
        // LÓGICA / APLICACIÓN (Logic) -> ¡Esta es la que te faltaba registrar!
        //services.AddScoped<ILoginService, LoginService>();
        services.AddScoped<ILoginService, LoginService>(provider =>
        {
            var repo = provider.GetRequiredService<IAuthUserReadRepository>();
            return new LoginService(repo);
        });
        // CONTROLADOR (Para web / stateless)
        //services.AddScoped<ILoginController, LoginController>();
        // PRESENTER (Para Windows forms)
        services.AddTransient<LoginPresenter>();
        // VISTAS (Presentation UI) -> Siempre de tipo Transient
        // Registra la vista tanto por su clase concreta como por su interfaz ILoginView
        services.AddTransient<FrmLoginService>();

        // 3. Construir el proveedor
        using var serviceProvider = services.BuildServiceProvider();

        // 4. Arrancar la aplicación
        var mainForm = serviceProvider.GetRequiredService<FrmLoginService>();
        var loginService = serviceProvider.GetRequiredService<ILoginService>();

        // 5. Presenter manual pasándole exactamente esa instancia de mainForm
        var loginPresenter = new LoginPresenter(mainForm, loginService);

        //var messageHandler = serviceProvider.GetRequiredService<AppMessageHandler>();
        //messageHandler.updateStatus("SQLite", "Creando tabla Usuarios", "OK");
        using (var frmTelemetry = new FrmTelemetryService())
        {
            // Le pasamos las trazas estilo MS-DOS antes de mostrarla
            messageHandler.updateStatus("SETUP", $" Error de comando: No se encuentra {dbConfig.DatabaseName}" , "");
            messageHandler.updateStatus("Options:", $"  [F2] Instalar base de datos    [F3] Salir" , "");

            messageHandler.updateStatus("SETUP", "Creando archivo SQLite...", "OK");
            Thread.Sleep(600);
            messageHandler.updateStatus("SQLite", "Generando tabla Usuarios...", "OK");
            Thread.Sleep(700);
            messageHandler.updateStatus("SQLite", "Generando tabla Configuracion...", "OK");
            Thread.Sleep(500);
            messageHandler.updateStatus("SEED", "Creando usuario ADMIN por defecto...", "OK");
            Thread.Sleep(600);
            messageHandler.updateStatus("SETUP", "Base de datos lista.", "DONE", confirmation: true);

            // Abrimos en modal y capturamos el resultado
            DialogResult resultado = frmTelemetry.ShowDialog();

            if (resultado == DialogResult.OK)
            {
                MessageBox.Show("pruebas....");
                // Servicio de creación/migración de SQLite
                // dbInitializer.InitializeDatabase();
            }
            else
            {
                throw new FileNotFoundException(
                    $"No se encontró la base de datos '{dbConfig.DatabaseName}' en la ruta '{dbConfig.LocalDatabasePath}'.");
            }
        }
        System.Windows.Forms.Application.Run(mainForm);
    }
    */
}
