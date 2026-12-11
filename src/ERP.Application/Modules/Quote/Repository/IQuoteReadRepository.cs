using ERP.Application.Modules.Quote;
using System;
using System.Collections.Generic;

namespace ERP.Application.Modules.Quote.Repository;

/// <summary>
/// Esta interfaz define la accion básica para leer datos de la tabla Presupuestos (Quote) en la base de datos.
/// </summary>
public interface IQuoteReadRepository
{
    /// <summary>
    /// Lee registro de Quote
    /// </summary>
    /// <param name="filter">El filtro.</param>
    /// <returns>Devuelve una lista de Presupuestos (dto).</returns>
    List<QuoteDto> Search(QuoteFilterDto filter);

    /// <summary>
    /// Comprueba la existencia del Id de presupuesto, busca por el Id asignado, no por el Id autonumerico.
    /// </summary>
    /// <param name="filter">El Id a buscar.</param>
    /// <returns>Devuelve verdadero si lo encuentra, en caso contrario false.</returns>
    bool SearchByQuoteInternalId(QuoteFilterDto filter);

}