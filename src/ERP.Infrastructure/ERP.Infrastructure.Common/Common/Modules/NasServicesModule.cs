using System;
using System.Collections.Generic;

using ERP.Application.Authentication.Nas;
using ERP.Application.Modules.Nas.Repository;
using ERP.Application.Modules.Nas.Service;
using ERP.Domain.Entity.AppConfig;
using ERP.Domain.Interfaces.Authentication;
using ERP.Infrastructure.Services.Nas;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Infrastructure.Common.Start.Modules;

internal static class NasServicesModule
{
    public static IServiceCollection AddNasServicesModule(this IServiceCollection services)
    {
        // 1. Permisos
        services.AddSingleton<INasConfig>(sp => (INasConfig)sp.GetRequiredService<IDatabaseConfig>());
        services.AddSingleton<INasSessionContext, NasSessionContext>();
        services.AddSingleton<INasLoginService, NasLoginService>();

        // 2. Servicios NAS R/W
        services.AddTransient<INasReadService, NasReadService>();
        //services.AddTransient<INasWriteService, RolesWriteService>();

        // 3. Repositorios NAS R/W.
        services.AddHttpClient<INasReadRepository, NasReadRepository>(client =>
        {
            client.BaseAddress = new Uri("http://localhost:8080/");
        });

        //services.AddTransient<INasWriteRepository, NasWriteRepository>();

        return services;
    }
}
