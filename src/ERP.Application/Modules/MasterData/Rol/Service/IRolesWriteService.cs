using System;
using ERP.Application.Common;
using ERP.Application.Modules.MasterData.Rol;

/// <summary>
/// Define las operaciones de lógica de negocio para la gestión de Roles.
/// </summary>

namespace ERP.Application.Modules.MasterData.Rol.Service;

public interface IRolesWriteService
{
    /// <summary>
    /// Registra un nuevo Rol en el sistema tras validar sus datos.
    /// </summary>
    /// <param name="rol">Objeto DTO con los datos del Rol a crear.</param>
    /// <returns>Devuelve verdadero si la operación es satisfactoria, falso en caso contrario.</returns>
    OperationResult InsertRol(RolesDto rol);

    /// <summary>
    /// Modifica un Rol en el sistema tras validar sus datos.
    /// </summary>
    /// <param name="rol">Objeto DTO con los datos del Rol a modificar.</param>
    /// <returns>Devuelve verdadero si la operación es satisfactoria, falso en caso contrario.</returns>
    OperationResult UpdateRol(RolesDto rol);

    /// <summary>
    /// Elimina un Rol en el sistema tras validar sus datos.
    /// </summary>
    /// <param name="rol">Objeto DTO con los datos del Rol a eliminar, por Id.</param>
    /// <returns>Devuelve verdadero si la operación es satisfactoria, falso en caso contrario.</returns>
    OperationResult DeleteRol(RolesDto rol);

}
