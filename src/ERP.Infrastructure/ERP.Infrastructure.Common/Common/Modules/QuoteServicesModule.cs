using System;
using System.Collections.Generic;

using ERP.Application.Modules.Quote.Repository;
using ERP.Application.Modules.Quote.Service;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Infrastructure.Common.Start.Modules;

internal static class QuoteServicesModule
{
    public static IServiceCollection AddQuoteServicesModule(this IServiceCollection services)
    {
        // 1. Servicios Quote R/W
        services.AddTransient<IQuoteReadService, QuoteReadService>();
        //services.AddTransient<IQuoteWriteService, QuoteWriteService>();

        // 2. Repositorios Quote R/W.
        //services.AddTransient<IQuoteReadRepository, SqliteQuoteReadRepository>();
        //services.AddTransient<IQuoteWriteRepository, SqliteQuoteWriteRepository>();

        return services;
    }
}
