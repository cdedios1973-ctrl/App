using System;
using System.Collections.Generic;

using ERP.Application.Authentication.Auth;
using ERP.Domain.Interfaces.Authentication;
using ERP.Infrastructure.Common.Security;
using Microsoft.Extensions.DependencyInjection;
using System.Runtime.Versioning;

namespace ERP.Infrastructure.Common.Start.Modules;

internal static class SecurityServicesModule
{
    [SupportedOSPlatform("windows")]
    public static IServiceCollection AddSecurity(this IServiceCollection services)
    {
        // 1. Seguridad 'WindowsEnvironmentContext' : contenedor de nombre de pc.
        services.AddSingleton<IEnvironmentContext, WindowsEnvironmentContext>();
        // 2. Seguridad 'SessionContext' : contenedor de sesion del usuario una vez validado en la base de datos.
        services.AddSingleton<ISessionContext, SessionContext>();

        return services;
    }
}
