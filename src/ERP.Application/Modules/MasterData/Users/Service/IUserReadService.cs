using ERP.Application.Modules.MasterData.Users;
using System;
using System.Collections.Generic;

/// <summary>
/// Define la operación de búsqueda para la gestión de usuarios.
/// </summary>

namespace ERP.Application.Modules.MasterData.Users.Service;

public interface IUserReadService
{
    /// <summary>
    /// Registra un nuevo usuario en el sistema tras validar sus datos.
    /// </summary>
    /// <param name="filter">Parametros de búsqueda.</param>
    /// <returns>Devuelve una lista con los usuarios encontrados en el Respoitorio.</returns>
    List<UserDto>? SearchUsers(UserFilterDto filter);

}
