using System;
using ERP.Application.Common;
using ERP.Application.Modules.Users;
using ERP.Application.Modules.Users.Service;
using ERP.Application.Modules.Rol;
using ERP.Application.Modules.Rol.Service;
using ERP.Domain.Interfaces.Authentication;
using System.Diagnostics;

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
        this._view = userView;
        this._sessionContext = sessionContext ?? throw new UnauthorizedAccessException(nameof(sessionContext));
        this._userReadService = userReadService ?? throw new ArgumentNullException(nameof(userReadService));
        this._userWriteService = userWriteService ?? throw new ArgumentNullException(nameof(userWriteService));
        this._rolesReadService = rolesReadService ?? throw new ArgumentNullException(nameof(rolesReadService));

        this._view.ApplyFilterClick += OnApplyFilter;
        this._view.ViewLoaded += OnViewLoaded;
        this._view.InsertClick += OnInsertClick;
        this._view.UpdateClick += OnUpdateClick;
        this._view.DeleteClick += OnDeleteClick;
        this._view.CloseClick += OnCloseClick;
    }

    private void OnCloseClick(object? sender, EventArgs e)
    {
        this._view.InsertClick -= OnInsertClick;
        this._view.UpdateClick -= OnUpdateClick;
        this._view.DeleteClick -= OnDeleteClick;
        this._view.ApplyFilterClick -= OnApplyFilter;
        this._view.ViewLoaded -= OnViewLoaded;
        this._view.CloseClick -= OnCloseClick;
    }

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

    //private async void OnInsertClick(object? sender, UserDto userDto)
    private void OnInsertClick(object? sender, EventArgs e)
    {

        // El Presenter tiene el control total de qué recoge y cómo arma el DTO
        var newUser = new UserDto( 
            id: 0,
            countryIdentity: this._view.CountryIdentity.Trim(),
            name: this._view.UserName.Trim(),
            surname: this._view.UserSurname.Trim(),
            address: this._view.UserAddress.Trim(),
            fk_Role: this._view.SelectedRoleId,
            active: this._view.IsUserActive
        );

        OperationResult result = this._userWriteService.InsertUser(newUser);
        // ...
    }

    private void OnUpdateClick(object? sender, UserDto userDto)
    {
        OperationResult result = this._userWriteService.UpdateUser(userDto);
        // Manejar resultado...
    }

    private void OnDeleteClick(object? sender, UserDto userDto)
    {
        OperationResult result = this._userWriteService.DeleteUser(userDto);
        // Manejar resultado...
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