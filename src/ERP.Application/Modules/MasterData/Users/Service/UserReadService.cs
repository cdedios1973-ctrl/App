using System;
using System.Collections.Generic;
using ERP.Application.Modules.MasterData.Users;
using ERP.Application.Modules.MasterData.Users.Repository;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Modules.MasterData.Users.Service;

public sealed class UserReadService : IUserReadService
{
    private readonly ISessionContext _sessionContext;
    private readonly IUserReadRepository _userReadRepository;

    public UserReadService(ISessionContext sessionContext, IUserReadRepository userReadRepository)
    {
        this._sessionContext = sessionContext ?? throw new ArgumentNullException(nameof(sessionContext));
        this._userReadRepository = userReadRepository ?? throw new ArgumentNullException(nameof(userReadRepository));
    }

    public List<UserDto> SearchUsers(UserFilterDto filter)
    {
        if (!this._sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("El usuario no tiene permisos para acceder a este área, contacte con el Administrador del sistema.");

        return this._userReadRepository.Search(filter);
    }
}

