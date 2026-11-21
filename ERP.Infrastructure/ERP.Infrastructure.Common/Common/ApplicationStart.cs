using System;
using Microsoft.Extensions.DependencyInjection;
using ERP.Infrastructure.Common.Start.Modules;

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
        this._services
            .AddInternalTools()
            .AddSecurity()
            .AddConfiguration()
            .AddRepositories()
            .AddBusinessServices();
    }
}