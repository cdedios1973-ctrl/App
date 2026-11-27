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

// TODO: el sessionContext para los permisos.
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
        this._view = userView ?? throw new ArgumentNullException(nameof(userView));
        this._sessionContext = sessionContext ?? throw new UnauthorizedAccessException(nameof(sessionContext));
        this._userReadService = userReadService ?? throw new ArgumentNullException(nameof(userReadService));
        this._userWriteService = userWriteService ?? throw new ArgumentNullException(nameof(userWriteService));
        this._rolesReadService = rolesReadService ?? throw new ArgumentNullException(nameof(rolesReadService));

        this._view.InsertClick += OnInsertClick;
        this._view.UpdateClick += OnUpdateClick;
        this._view.DeleteClick += OnDeleteClick;
        this._view.ApplyFilterClick += OnApplyFilter;
        this._view.ViewLoaded += OnViewLoaded;
        this._view.ViewClosed += OnViewClosed;
    }

    private void OnViewLoaded(object? sender, EventArgs e)
    {
        var users = this._userReadService.SearchUsers(new UserFilterDto(0, 0, true, null, null));
        var roles = this._rolesReadService.SearchRoles(new RolesFilterDto(0, "%", ""));
        this._view.SetUsers(users);
        this._view.SetRoles(roles);
    }

    private void OnViewClosed(object? sender, EventArgs e)
    {
        this._view.InsertClick -= OnInsertClick;
        this._view.UpdateClick -= OnUpdateClick;
        this._view.DeleteClick -= OnDeleteClick;
        this._view.ApplyFilterClick -= OnApplyFilter;
        this._view.ViewLoaded -= OnViewLoaded;
        this._view.ViewClosed -= OnViewClosed;
    }

    private void OnApplyFilter(object? sender, EventArgs e)
    {
        var filteredUsers = this._userReadService.SearchUsers(new UserFilterDto(0, 0, this._view.FilterActive, null, this._view.FilterSurname?.Trim()));
        this._view.SetUsers(filteredUsers);
    }

    //private async void OnInsertClick(object? sender, UserDto userDto)
    private void OnInsertClick(object? sender, EventArgs e)
    {
        // Manejar resultado...
        var newUser = MapRawData(this._view);
        OperationResult result = this._userWriteService.InsertUser(newUser);
    }

    private void OnUpdateClick(object? sender, EventArgs e)
    {
        // Manejar resultado...
        var editUser = MapRawData(this._view);
        OperationResult result = this._userWriteService.UpdateUser(editUser);
    }

    private void OnDeleteClick(object? sender, EventArgs e)
    {
        // Manejar resultado...
        var deleteUser = MapRawData(this._view);
        OperationResult result = this._userWriteService.DeleteUser(deleteUser);
    }

    private static UserDto MapRawData(IUsersView view)
    {
        return new UserDto(
            id: view.UserId,
            name: view.User_Name.Trim(),
            surname: view.Surname.Trim(),
            address: view.Address.Trim(),
            countryIdentity: view.CountryIdentity.Trim(),
            fk_role: view.SelectedRoleId,
            active: view.Active
            );
    }
}