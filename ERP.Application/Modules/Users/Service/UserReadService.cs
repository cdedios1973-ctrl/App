using System;
using System.Collections.Generic;
using ERP.Application.Modules.Users.Repository;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Modules.Users.Service;

public sealed class UserReadService : IUserReadService
{
    private readonly ISessionContext _sessionContext;
    private readonly IUserReadRepository _userReadRepository;

    public UserReadService(ISessionContext sessionContext, IUserReadRepository userReadRepository)
    {
        _sessionContext = sessionContext ?? throw new ArgumentNullException(nameof(sessionContext));
        _userReadRepository = userReadRepository ?? throw new ArgumentNullException(nameof(userReadRepository));
    }

    public List<UserDto> GetUsersByActive(bool onlyActive = true)
    {
        if (!_sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("El usuario no tiene permisos para acceder a este área, contacte con el Administrador del sistema.");

        return _userReadRepository.GetByActiveStatus(onlyActive);
    }

    public List<UserDto> FindUsersByName(string name, bool onlyActive = true)
    {
        if (!_sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("El usuario no tiene permisos para acceder a este área, contacte con el Administrador del sistema.");

        if (string.IsNullOrWhiteSpace(name))
            return GetUsersByActive(onlyActive);

        return _userReadRepository.FindByName(name, onlyActive);
    }
}

