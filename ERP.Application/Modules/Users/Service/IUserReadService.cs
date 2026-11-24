using System;
using System.Collections.Generic;

/// <summary>
/// Define la operación de búsqueda para la gestión de usuarios.
/// </summary>

namespace ERP.Application.Modules.Users.Service;

public interface IUserReadService
{
    /// <summary>
    /// Registra un nuevo usuario en el sistema tras validar sus datos.
    /// </summary>
    /// <param name="isActive">Parametroque indica si el usuario esta activo o no.</param>
    /// <returns>Devuelve una lista con los usuarios encontrados en el Respoitorio.</returns>
    List<UserDto>? GetUsersByActive(bool onlyActive = true);

    List<UserDto> FindUsersByName(string name, bool onlyActive = true);

}
