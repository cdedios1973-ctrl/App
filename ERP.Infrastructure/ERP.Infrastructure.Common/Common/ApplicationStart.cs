using System;
using Microsoft.Extensions.DependencyInjection;
using ERP.Infrastructure.Common.Start.Modules;

namespace ERP.Infrastructure.Common.Start;

internal sealed class ApplicationStart
{
    private readonly IServiceCollection _services;
    
    public ApplicationStart(IServiceCollection services)
    {
        this._services = services;
    }

    public void Initialize()
    {

        this._services
            .AddInternalTools()
            .AddSecurity()
            .AddConfiguration()
            .AddRepositories()
            .AddBusinessServices();

        // 1. (Patron Singleton) Herramientas básicas
        //this._services.AddSingleton<LocalFileSystemChecker>();
        //this._services.AddSingleton<IFileSystemChecker>(sp => sp.GetRequiredService<LocalFileSystemChecker>());
        //this._services.AddSingleton<IFileSystemCreator>(sp => sp.GetRequiredService<LocalFileSystemChecker>());
        //this._services.AddSingleton<IFilePathResolver>(sp => sp.GetRequiredService<LocalFileSystemChecker>());
        //this._services.AddSingleton<IAppStatusNotifier, AppStatusNotifier>();
        // 2. (Patron Singleton) Seguridad
        //this._services.AddSingleton<IEnvironmentContext, WindowsEnvironmentContext>();
        //this._services.AddSingleton<ISessionContext, SessionContext>();
        // 3. (Patron Singleton) Configuración
        //this._services.AddSingleton<ApplicationSettings>();
        //this._services.AddSingleton<IDatabaseConfig>(p => p.GetRequiredService<ApplicationSettings>().GetValues());
        //this._services.AddSingleton<IStorageConfig>(p => p.GetRequiredService<ApplicationSettings>().GetValues());
        // 4. (Patron Transient) Base de datos y repositorios
        //this._services.AddSingleton<IConnectionStringService, SqliteConnectionStringService>();
        //this._services.AddTransient<IAuthUserReadRepository, SqliteAuthUserRepository>();
        //this._services.AddTransient<IUserWriteRepository, SqliteUserWriteRepository>();
        //this._services.AddTransient<ICreateRepository, SqLiteDbInstaller>();
        // 5. (Patron Transient) Servicios de negocio
        //this._services.AddTransient<ILoginService, LoginService>();
        //this._services.AddTransient<IDatabaseService, DatabaseService>();
    }
}