using System;
using System.Security;
using ERP.Application.Common;
using ERP.Application.Modules.Rol.Repository;
using ERP.Domain.Entity;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Modules.Rol.Service;

public sealed class RolesWriteService : IRolesWriteService
{
    private readonly ISessionContext _sessionContext;
    private readonly IRolesWriteRepository _rolRepository;

    public RolesWriteService(ISessionContext sessionContext, IRolesWriteRepository rolRepository)
    {
        if (rolRepository == null)
            throw new ArgumentNullException(nameof(rolRepository));

        if(sessionContext == null) 
            throw new SecurityException(nameof(sessionContext));

        this._sessionContext = sessionContext;
        this._rolRepository = rolRepository;
    }

    public OperationResult InsertRol(RolesDto rol)
    {
        if(this._sessionContext.GetCurrentUserId() <= 0)
            return OperationResult.Failure("Usuario sin permisos");

        var validation = CheckDtoValidation(rol);
        if (validation.Count > 0)
            return OperationResult.Failure(validation);

        // TODO : Crear la consulta en el repositorio
        // if(this._this._rolReadRepository.Exist(new RolesQuery(rol.Name));
        //return OperationResult.Failure("Ya existe un Rol con este Nombre.");

        var entity = new Roles(rol.Id, rol.Name, rol.Description);
        bool suceess = this._rolRepository.Insert(entity);

        return suceess
            ? OperationResult.Success()
            : OperationResult.Failure("No se pudo guardar el Rol en la base de datos.");
    }

    public OperationResult UpdateRol(RolesDto rol)
    {
        if (this._sessionContext.GetCurrentUserId() <= 0)
            return OperationResult.Failure("Usuario sin permisos");

        var validation = CheckDtoValidation(rol);
        if (validation.Count > 0)
            return OperationResult.Failure(validation);

        var entity = new Roles(rol.Id, rol.Name, rol.Description);
        bool suceess = this._rolRepository.Update(entity);

        return suceess
            ? OperationResult.Success()
            : OperationResult.Failure("No se pudo guardar en la base de datos.");
    }

    public OperationResult DeleteRol(RolesDto rol)
    {
        if (this._sessionContext.GetCurrentUserId() <= 0)
            return OperationResult.Failure("Usuario sin permisos");

        if (rol == null || rol.Id <= 0)
            return OperationResult.Failure("El Rol seleccionado no es válido para eliminar.");

        bool suceess = false;
        if (rol.Id > 0)
        {
            var entity = new Roles(rol.Id, rol.Name, rol.Description);
            suceess = this._rolRepository.Delete(entity);
        }
        return suceess ? OperationResult.Success() : OperationResult.Failure("No se pudo guardar en la base de datos.");
    }

    private static List<string> CheckDtoValidation(RolesDto rol)
    {
        var errors = new List<string>();
        if (rol == null)
        {
            errors.Add("Los datos del Rol no pueden ser nulos.");
            return errors;
        }
        if (string.IsNullOrWhiteSpace(rol.Name))
            errors.Add("El nombre es obligatorio.");

        return errors;
    }
}