using System;
using System.Collections.Generic;

namespace ERP.Application.Modules.Nas.Service;

/// <summary>
/// Esta interfaz define la accion básica para leer datos del NAS.
/// </summary>
public interface INasReadService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="NasFilterDto">El filtro.</param>
    /// <returns>Devuelve una lista de documentos (dto).</returns>
    List<NasDocumentDto> SearchDocument(NasFilterDto filter);
    //bool SearchByDocumentIdentity(NasFilterDto filter); // 

}