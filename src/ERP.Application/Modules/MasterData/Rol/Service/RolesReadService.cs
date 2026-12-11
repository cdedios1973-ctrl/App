using System;
using System.Collections.Generic;
using ERP.Application.Modules.MasterData.Rol;
using ERP.Application.Modules.MasterData.Rol.Repository;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Modules.MasterData.Rol.Service;

public sealed class RolesReadService : IRolesReadService
{
    private readonly ISessionContext _sessionContext;
    private readonly IRolesReadRepository _rolReadRepository;

    public RolesReadService(ISessionContext sessionContext, IRolesReadRepository rolReadRepository)
    {
        this._sessionContext = sessionContext ?? throw new ArgumentNullException(nameof(sessionContext));
        this._rolReadRepository = rolReadRepository ?? throw new ArgumentNullException(nameof(rolReadRepository));
    }

    public List<RolesDto> SearchRoles(RolesFilterDto filter)
    {
        if (!this._sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("El usuario no tiene permisos para acceder a este área, contacte con el Administrador del sistema.");

        return this._rolReadRepository.Search(filter);
    }
}

