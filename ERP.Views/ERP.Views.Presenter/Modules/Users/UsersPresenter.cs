using System;
using ERP.Application.Common;
using ERP.Application.Modules.Users;
using ERP.Application.Modules.Users.Service;
using ERP.Application.Modules.Rol;
using ERP.Application.Modules.Rol.Service;
using ERP.Domain.Interfaces.Authentication;

/// <summary>
/// 
/// </summary>
namespace ERP.Views.Presenter.Modules.Users;

public sealed class UsersPresenter
{
    private readonly IUsersView _view;
    private readonly ISessionContext _sessionContext;
    private readonly IUserReadService _userReadService;
    private readonly IRolesReadService _rolesReadService;
    private readonly IUserWriteService _userWriteService;

    public UsersPresenter(IUsersView userView, ISessionContext sessionContext, 
        IUserWriteService userWriteService, IUserReadService userReadService,
        IRolesReadService rolesReadService)
    {
        this._view = userView;
        this._sessionContext = sessionContext ?? throw new UnauthorizedAccessException(nameof(sessionContext));
        this._userReadService = userReadService ?? throw new ArgumentNullException(nameof(userReadService));
        this._userWriteService = userWriteService ?? throw new ArgumentNullException(nameof(userWriteService));
        this._rolesReadService = rolesReadService ?? throw new ArgumentNullException(nameof(rolesReadService));

        this._view.ApplyFilterClick += OnApplyFilter;
        this._view.ViewLoaded += OnViewLoaded;
    }

    // TODO: el sessionContext para los permisos.
    private void OnApplyFilter(object? sender, EventArgs e)
    {
        string surnameFilter = this._view.SurnameFilter;
        bool active = this._view.ActiveUsers;

        var filteredUsers = this._userReadService.SearchUsers(new UserFilterDto(0, 0, active, null, surnameFilter?.Trim()));
        this._view.SetUsers(filteredUsers);
    }

    private void OnViewLoaded(object? sender, EventArgs e)
    {
        var users = this._userReadService.SearchUsers(new UserFilterDto(0, 0, true, null, "a"));
        var roles = this._rolesReadService.SearchRoles(new RolesFilterDto(0,"%",""));
        this._view.SetUsers(users);
        this._view.SetRoles(roles);
    }

    public void ExecuteRegister(UserDto userRawData)
    {

        OperationResult result = this._userWriteService.InsertUser(userRawData);

        if (result.IsSuccess)
        {
            // this._view.
            // Todo fue bien: avisar a la vista de que se guardó
        }
        else
        {
            // Algo falló: pasar result.Errors a la vista para pintarlos
        }
    }
}