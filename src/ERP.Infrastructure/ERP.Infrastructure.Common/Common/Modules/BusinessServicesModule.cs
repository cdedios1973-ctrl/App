using System;
using System.Collections.Generic;
using ERP.Application.Authentication.LoginService;
using ERP.Application.DemoSetup.Service;
using Microsoft.Extensions.DependencyInjection;
using ERP.Application.Modules.MasterData.Rol.Service;
using ERP.Application.Modules.MasterData.Users.Service;

namespace ERP.Infrastructure.Common.Start.Modules;

internal static class BusinessServicesModule
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddTransient<ILoginService, LoginService>();
        services.AddTransient<IDatabaseService, DatabaseService>();

        services.AddTransient<IUserReadService, UserReadService>();
        services.AddTransient<IUserWriteService, UserWriteService>();

        services.AddTransient<IRolesReadService, RolesReadService>();
        services.AddTransient<IRolesWriteService, RolesWriteService>();

        return services;
    }
}
