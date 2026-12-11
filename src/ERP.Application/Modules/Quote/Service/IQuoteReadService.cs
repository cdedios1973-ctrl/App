using ERP.Application.Modules.Quote;
using System;
using System.Collections.Generic;

/// <summary>
/// Define la operación de búsqueda para la gestión de Presupuestos.
/// </summary>

namespace ERP.Application.Modules.Quote.Service;

public interface IQuoteReadService
{
    /// <summary>
    /// Consulta a la base de datos por los registros de Presupuestos.
    /// </summary>
    /// <param name="filter">Parametros de búsqueda.</param>
    /// <returns>Devuelve una lista con los Presupuestos encontrados en el Respoitorio.</returns>
    List<QuoteDto>? SearchQuote(QuoteFilterDto filter);

}
