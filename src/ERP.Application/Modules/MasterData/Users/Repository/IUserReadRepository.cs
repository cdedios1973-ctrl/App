using ERP.Application.Modules.MasterData.Users;
using System;
using System.Collections.Generic;

namespace ERP.Application.Modules.MasterData.Users.Repository;

/// <summary>
/// Esta interfaz define la accion básica para leer datos de la tabla User en la base de datos.
/// </summary>
public interface IUserReadRepository
{
    /// <summary>
    /// Lee registro de usuario. Requiere nivel de permiso 1 o superior.
    /// </summary>
    /// <param name="filter">El filtro.</param>
    /// <returns>Devuelve una lista de usuarios (dto).</returns>
    List<UserDto> Search(UserFilterDto filter);
    bool SearchByCountryIdentity(UserFilterDto filter);

}