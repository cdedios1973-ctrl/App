using System;
using ERP.Domain.Entity;

namespace ERP.Application.Modules.MasterData.Rol.Repository;

/// <summary>
/// Esta interfaz define las acciones básicas para guardar, cambiar o borrar (soft-delete) registros de la base de datos.
/// </summary>
public interface IRolesWriteRepository
{
    /// <summary>
    /// Guarda un registro nuevo.
    /// </summary>
    /// <param name="role">Procesa la entidad Roles.</param>
    /// <returns>Devuelve true si el registro se insertó correctamente; de lo contrario false.</returns>
    bool Insert(Roles role);

    /// <summary>
    /// Modifica un registro existente.
    /// </summary>
    /// <param name="role">Procesa la entidad Roles.</param>
    /// <returns>Devuelve true si el registro se modificó correctamente; de lo contrario false.</returns>
    bool Update(Roles role);
    /// <summary>
    /// Borra un registro.
    /// </summary>
    /// <param name="role">Procesa la entidad Roles.</param>
    /// <returns>Devuelve true si el registro se eliminó (soft-delete) correctamente; de lo contrario false.</returns>
    bool Delete(Roles role);

}