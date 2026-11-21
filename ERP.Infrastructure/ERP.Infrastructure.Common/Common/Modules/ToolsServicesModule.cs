using System;
using System.Collections.Generic;
using ERP.Domain.Events;
using ERP.Domain.Interfaces.Files;
using ERP.Infrastructure.Services.Files;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Infrastructure.Common.Start.Modules;

internal static class ToolsServicesModule
{
    public static IServiceCollection AddInternalTools(this IServiceCollection services)
    {
        // 1. LocalFileSystemChecker : Encargado de buscar rutas, y crear directorio inicial
        services.AddSingleton<LocalFileSystemChecker>();
        services.AddSingleton<IFileSystemChecker>(sp => sp.GetRequiredService<LocalFileSystemChecker>());
        services.AddSingleton<IFileSystemCreator>(sp => sp.GetRequiredService<LocalFileSystemChecker>());
        services.AddSingleton<IFilePathResolver>(sp => sp.GetRequiredService<LocalFileSystemChecker>());
        // 2. AppStatusNotifier : Encargado de notificar mensajes al instalador
        services.AddSingleton<IAppStatusNotifier, AppStatusNotifier>();

        return services;
    }
}
