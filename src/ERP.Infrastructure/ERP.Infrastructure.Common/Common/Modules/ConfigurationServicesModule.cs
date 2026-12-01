using System;
using System.Collections.Generic;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Entity.AppConfig;
using ERP.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Infrastructure.Common.Start.Modules;

internal static class ConfigurationServicesModule
{
    public static IServiceCollection AddConfiguration(this IServiceCollection services)
    {
        // 1. 'ApplicationSettings' : Contenedor de la cadena de conexion y rutas de acceso.
        services.AddSingleton<ApplicationSettings>();
        services.AddSingleton<IDatabaseConfig>(p => p.GetRequiredService<ApplicationSettings>().GetValues());
        services.AddSingleton<IStorageConfig>(p => p.GetRequiredService<ApplicationSettings>().GetValues());
        // 2. 'SqliteConnectionStringService' : Lector de Connection String 
        services.AddSingleton<IConnectionStringService, SqliteConnectionStringService>();

        return services;
    }
}
