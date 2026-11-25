using System;
using System.Collections.Generic;
using ERP.Application.Modules.Rol;
using ERP.Application.Modules.Users;

namespace ERP.Views.Presenter.Modules.Users;

public interface IUsersView
{
    string SurnameFilter { get; }
    bool ActiveUsers { get; }

    UserDto SelectedUser { get; }

    event EventHandler? InsertClick;
    event EventHandler<UserDto>? UpdateClick;
    event EventHandler<UserDto>? DeleteClick;
    event EventHandler? CloseClick;
    event EventHandler? ApplyFilterClick;
    event EventHandler? ViewClosed;
    event EventHandler? ViewLoaded;

    void SetUsers(List<UserDto> users);
    void SetRoles(List<RolesDto> roles);
    void CloseForm();

}
