using System;
using ERP.Application.Common;
using ERP.Application.Modules.MasterData.Users;

/// <summary>
/// Define las operaciones de lógica de negocio para la gestión de usuarios.
/// </summary>

namespace ERP.Application.Modules.MasterData.Users.Service;

public interface IUserWriteService
{
    /// <summary>
    /// Registra un nuevo usuario en el sistema tras validar sus datos.
    /// </summary>
    /// <param name="user">Objeto DTO con los datos del usuario a crear.</param>
    /// <returns>Devuelve verdadero si la operación es satisfactoria, falso en caso contrario.</returns>
    OperationResult InsertUser(UserDto user);

    /// <summary>
    /// Modifica un usuario en el sistema tras validar sus datos.
    /// </summary>
    /// <param name="user">Objeto DTO con los datos del usuario a modificar.</param>
    /// <returns>Devuelve verdadero si la operación es satisfactoria, falso en caso contrario.</returns>
    OperationResult UpdateUser(UserDto user);

    /// <summary>
    /// Elimina un usuario en el sistema tras validar sus datos.
    /// </summary>
    /// <param name="user">Objeto DTO con los datos del usuario a eliminar, por Id.</param>
    /// <returns>Devuelve verdadero si la operación es satisfactoria, falso en caso contrario.</returns>
    OperationResult DeleteUser(UserDto user);

}
