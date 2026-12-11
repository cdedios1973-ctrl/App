using ERP.Application.Modules.MasterData.Rol;
using System;
using System.Collections.Generic;

/// <summary>
/// Define la operación de búsqueda para la gestión de Roles.
/// </summary>

namespace ERP.Application.Modules.MasterData.Rol.Service;

public interface IRolesReadService
{
    /// <summary>
    /// Registra un nuevo usuario en el sistema tras validar sus datos.
    /// </summary>
    /// <param name="filter">Parametros de búsqueda.</param>
    /// <returns>Devuelve una lista con los Roles encontrados en el Respoitorio.</returns>
    List<RolesDto>? SearchRoles(RolesFilterDto filter);

}
