using System;
using System.Collections.Generic;
using ERP.Application.Interfaces.LoginService;
using ERP.Application.Services;
using ERP.Application.Services.Database;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Infrastructure.Common.Start.Modules;

internal static class BusinessServicesModule
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddTransient<ILoginService, LoginService>();
        services.AddTransient<IDatabaseService, DatabaseService>();

        return services;
    }
}
