using System;
using Microsoft.Extensions.DependencyInjection;
using ERP.Infrastructure.Common.Start.Modules;

namespace ERP.Infrastructure.Common.Start;

public static class ApplicationStart
{
    // TODO : hacer por espacios de nombres o modulos
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        return services
            .AddInternalTools()
            .AddSecurity()
            .AddConfiguration()
            .AddRepositories()
            .AddBusinessServices();
    }
}
