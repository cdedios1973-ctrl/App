using System;
using ERP.Application.Common;
using ERP.Application.Modules.Users.Repository;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Modules.Users.Service;

// TODO : Implemnentar OperationResult

public sealed class UserReadService : IUserReadService
{
    private readonly ISessionContext _sessionContext;
    private readonly IUserReadRepository _userReadRepository;

    public UserReadService(ISessionContext sessionContext, IUserReadRepository userReadRepository)
    {
        this._sessionContext = sessionContext;
        this._userReadRepository = userReadRepository;
    }

    public List<UserDto>? GetUsers(string filter, int onlyActive)
    {
        if(!this._sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("El usuario no tiene permisos a este área, contacte con el Administrador del sistema.");

        // TODO: añadir campo a la base de datos si el usuario esta activo no.
        // TODO: hara falta el UserQuery...

        var userDto = new UserDto(0, "", filter, "", "", onlyActive);

        return this._userReadRepository.Find(userDto);
    }
}
