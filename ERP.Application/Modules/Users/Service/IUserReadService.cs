using System;
using System.Collections.Generic;

namespace ERP.Application.Modules.Users.Service;
/// <summary>
/// Define la operación de búsqueda para la gestión de usuarios.
/// </summary>
public interface IUserReadService
{
    /// <summary>
    /// Registra un nuevo usuario en el sistema tras validar sus datos.
    /// </summary>
    /// <param name="filter">Parametro con parte del nombre a buscar.</param>
    /// <param name="onlyActive">Parametroque indica si el usuario esta activo o no.</param>
    /// <returns>Devuelve una lista con los usuarios encontrados en el Respoitorio.</returns>
    List<UserDto>? GetUsers(string filter, int onlyActive);

}
