using System;
using ERP.Application.Auth;
using ERP.Application.Interfaces.LoginService;
using ERP.Application.Interfaces.Persistence;
using ERP.Application.Services.Database;
using ERP.Application.Services;
using ERP.Application.Entity;
using ERP.Domain.Entity.AppConfig;
using ERP.Domain.Interfaces.Files;
using ERP.Domain.Events;
using ERP.Domain.Interfaces.Config;
using ERP.Domain.Interfaces.Security;
using ERP.Infrastructure.Common.Security;
using ERP.Infrastructure.Sqlite.Installation;
using ERP.Infrastructure.Services;
using ERP.Infrastructure.Services.Files;
using ERP.Infrastructure.Sqlite;
using Microsoft.Extensions.DependencyInjection;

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
        // 1. Herramientas básicas
        this._services.AddSingleton<LocalFileSystemChecker>();
        this._services.AddSingleton<IFileSystemChecker>(sp => sp.GetRequiredService<LocalFileSystemChecker>());
        this._services.AddSingleton<IFileSystemCreator>(sp => sp.GetRequiredService<LocalFileSystemChecker>());
        this._services.AddSingleton<IFilePathResolver>(sp => sp.GetRequiredService<LocalFileSystemChecker>());

        this._services.AddSingleton<IAppStatusNotifier, AppStatusNotifier>();

        // Seguridad
        this._services.AddSingleton<IEnvironmentContext, WindowsEnvironmentContext>();
        this._services.AddSingleton<ISessionContext, SessionContext>();

        // 2. Configuración
        this._services.AddSingleton<ApplicationSettings>();
        this._services.AddSingleton<IDatabaseConfig>(p => p.GetRequiredService<ApplicationSettings>().GetValues());
        this._services.AddSingleton<IStorageConfig>(p => p.GetRequiredService<ApplicationSettings>().GetValues());

        // 3. Base de datos y repositorios
        this._services.AddSingleton<IConnectionStringService, SqliteConnectionStringService>();
        this._services.AddTransient<IAuthUserReadRepository, SqliteAuthUserRepository>();
        this._services.AddTransient<IUserWriteRepository, SqliteUserWriteRepository>();
        this._services.AddTransient<ICreateRepository, SqLiteDbInstaller>();

        // 4. Servicios de negocio
        this._services.AddTransient<ILoginService, LoginService>();
        this._services.AddTransient<IDatabaseService, DatabaseService>();

    }
}