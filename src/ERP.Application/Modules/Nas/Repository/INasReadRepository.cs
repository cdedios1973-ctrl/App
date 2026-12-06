using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Application.Modules.Nas.Repository;

/// <summary>
/// Esta interfaz define la accion básica para leer datos del NAS.
/// </summary>
public interface INasReadRepository
{
    /// <summary>
    /// Devuelve una lista de dtos con los documentos.
    /// </summary>
    /// <param name="filter">El filtro.</param>
    /// <returns>Devuelve una lista de documentos (dto).</returns>
    Task<List<NasDocumentDto>> SearchByEntityIdentityAsync(NasFilterDto filter);
    Task<List<NasDocumentDto>> SearchByPendingAsync(NasFilterDto filter);

}