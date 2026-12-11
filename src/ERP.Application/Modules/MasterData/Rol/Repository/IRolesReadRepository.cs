using ERP.Application.Modules.MasterData.Rol;
using System;
using System.Collections.Generic;

namespace ERP.Application.Modules.MasterData.Rol.Repository;

/// <summary>
/// Esta interfaz define la accion básica para leer datos de la tabla Roles en la base de datos.
/// </summary>
public interface IRolesReadRepository
{
    /// <summary>
    /// Lee registro de Roles
    /// </summary>
    /// <param name="filter">El filtro.</param>
    /// <returns>Devuelve una lista de usuarios (dto).</returns>
    List<RolesDto> Search(RolesFilterDto filter);

    /// <summary>
    /// Comprueba la existencia del Nombre del Rol.
    /// </summary>
    /// <param name="filter">El Nombre a buscar.</param>
    /// <returns>Devuelve verdadero si lo encuentra, falso en caso contrario.</returns>
    bool SearchByName(RolesFilterDto filter);

}