using System;
using ERP.Application.Common;
using ERP.Application.Modules.MasterData.Rol;
using ERP.Application.Modules.MasterData.Rol.Repository;
using ERP.Domain.Entity;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Modules.MasterData.Rol.Service;

public sealed class RolesWriteService : IRolesWriteService
{
    private readonly ISessionContext _sessionContext;
    private readonly IRolesReadRepository _rolesReadRepository;
    private readonly IRolesWriteRepository _rolesWriteRepository;

    public RolesWriteService(ISessionContext sessionContext, IRolesReadRepository rolesReadRepository,  IRolesWriteRepository rolesWriteRepository)
    {
        this._sessionContext = sessionContext ?? throw new UnauthorizedAccessException(nameof(sessionContext));
        this._rolesReadRepository = rolesReadRepository ?? throw new ArgumentNullException(nameof(rolesReadRepository));
        this._rolesWriteRepository = rolesWriteRepository ?? throw new ArgumentNullException(nameof(rolesWriteRepository));
    }

    public OperationResult InsertRol(RolesDto rol)
    {
        this._sessionContext.EnsureAuthenticated();
        var validation = EnsureData(rol);

        if (validation.Count > 0 )
            return OperationResult.Failure(validation);

        var role = new Roles(rol.Id, rol.Name, rol.Description, rol.NasCanRead, rol.NasCanWrite);
        bool suceess = this._rolesWriteRepository.Insert(role);

        return suceess
            ? OperationResult.Success()
            : OperationResult.Failure("No se pudo guardar el Rol en la base de datos.");
    }

    public OperationResult UpdateRol(RolesDto rol)
    {
        this._sessionContext.EnsureAuthenticated();
        var validation = EnsureData(rol);

        if (validation.Count > 0)
            return OperationResult.Failure(validation);

        var role = new Roles(rol.Id, rol.Name, rol.Description, rol.NasCanRead, rol.NasCanWrite);
        bool suceess = this._rolesWriteRepository.Update(role);

        return suceess
            ? OperationResult.Success()
            : OperationResult.Failure("No se pudo guardar en la base de datos.");
    }

    public OperationResult DeleteRol(RolesDto rol)
    {
        this._sessionContext.EnsureAuthenticated();

        if (rol == null || rol.Id <= 0)
            return OperationResult.Failure("El Rol seleccionado no es válido para eliminar.");

        bool suceess = false;
        if (rol.Id > 0)
        {
            var role = new Roles(rol.Id, rol.Name, rol.Description, rol.NasCanRead, rol.NasCanWrite);
            suceess = this._rolesWriteRepository.Delete(role);
        }
        return suceess ? OperationResult.Success() : OperationResult.Failure("No se pudo guardar en la base de datos.");
    }

    private List<string> EnsureData(RolesDto rol)
    {
        var errors = new List<string>();
        if (rol == null)
        {
            errors.Add("Los datos del Rol no pueden ser nulos.");
            return errors;
        }
        if (string.IsNullOrWhiteSpace(rol.Name))
            errors.Add("El nombre es obligatorio.");

        if (this._rolesReadRepository.SearchByName(new RolesFilterDto(0, rol.Name, "")))
            errors.Add("Ya existe un Rol con ese nombre.");

        return errors;
    }
}