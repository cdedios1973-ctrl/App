using System;
using System.Collections.Generic;
using ERP.Application.Modules.Users.Repository;
using ERP.Application.Authentication.Repository;
using ERP.Application.DemoSetup.Repository;
using ERP.Infrastructure.Sqlite;
using ERP.Infrastructure.Sqlite.Installation;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Infrastructure.Common.Start.Modules;

internal static class RepositoryServicesModule
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        // 1. 'SqLiteDbInstaller' : Instalador de la base de datos demo.
        services.AddTransient<ICreateRepository, SqLiteDbInstaller>();
        // 2. Repositorios R/W.
        services.AddTransient<IAuthUserReadRepository, SqliteAuthUserRepository>();
        // 2.1 Usuarios.
        services.AddTransient<IUserReadRepository, SqliteUserReadRepository>();
        services.AddTransient<IUserWriteRepository, SqliteUserWriteRepository>();

        return services;
    }
}
