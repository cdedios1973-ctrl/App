using System;
using System.Collections.Generic;
using ERP.Application.Modules.Rol;
using ERP.Application.Modules.Users;

namespace ERP.Views.Presenter.Modules.Users;

public interface IUsersView
{
    // Filtros
    string FilterSurname { get; }
    bool FilterActive { get; }

    // Campos del formulario
    long UserId { get; }
    string User_Name { get; }
    string Surname { get; }
    string Address { get; }
    string CountryIdentity { get; }
    long SelectedRoleId { get; }
    bool Active { get; }

    UserDto? SelectedUser { get; }

    event EventHandler? InsertClick;
    event EventHandler? UpdateClick;
    event EventHandler? DeleteClick;
    event EventHandler? ApplyFilterClick;
    event EventHandler? ViewLoaded;
    event EventHandler? ViewClosed;

    void SetUsers(List<UserDto> users);
    void SetRoles(List<RolesDto> roles);

}
