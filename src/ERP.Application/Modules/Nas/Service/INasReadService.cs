using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Application.Modules.Nas.Service;

/// <summary>
/// Esta interfaz define la accion básica para leer datos del NAS.
/// </summary>
public interface INasReadService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="filter">El filtro.</param>
    /// <returns>Devuelve una lista de documentos (dto).</returns>
    Task<List<NasDocumentDto>> SearchDocumentAsync(NasFilterDto filter);
    //bool SearchByDocumentIdentity(NasFilterDto filter); // 

}