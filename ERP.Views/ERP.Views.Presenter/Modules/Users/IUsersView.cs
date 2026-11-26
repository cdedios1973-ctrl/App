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

    // Campos del formulario (lectura y escritura para alta/edición)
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
    event EventHandler? CloseClick;
    event EventHandler? ApplyFilterClick;
    event EventHandler? ViewClosed;
    event EventHandler? ViewLoaded;

    void SetUsers(List<UserDto> users);
    void SetRoles(List<RolesDto> roles);
    void CloseForm();

}
