using System;
using System.Collections.Generic;
using ERP.Application.Authentication.LoginService;
using ERP.Application.DemoSetup.Service;
using ERP.Application.Modules.Users.Service;
using ERP.Application.Modules.Rol.Service;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Infrastructure.Common.Start.Modules;

internal static class BusinessServicesModule
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddTransient<ILoginService, LoginService>();
        services.AddTransient<IDatabaseService, DatabaseService>();

        services.AddTransient<IUserReadService, UserReadService>();
        services.AddTransient<IUserWriteService, UserWriteService>();

        services.AddTransient<IRolesReadService, RolesrReadService>();
        services.AddTransient<IRolesWriteService, RolesWriteService>();

        return services;
    }
}
