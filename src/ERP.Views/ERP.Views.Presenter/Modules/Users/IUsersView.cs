using System;
using System.Collections.Generic;
using ERP.Application.Modules.MasterData.Rol;
using ERP.Application.Modules.MasterData.Users;
using ERP.Application.Modules.Nas;

namespace ERP.Views.Presenter.Modules.Users;

public interface IUsersView
{
    // Filtros
    string FilterSurname { get; }
    bool? FilterActive { get; }

    // Campos del formulario
    long UserId { get; set; }
    string User_Name { get; set; }
    string Surname { get; set; }
    string Address { get; set; }
    string CountryIdentity { get; set; }
    long SelectedRoleId { get; set; }
    bool IsActive { get; set; }

    UserDto? SelectedUser { get; }

    event EventHandler? SelectDoubleClick; // <--
    event EventHandler? SaveClick;
    event EventHandler? DeleteClick;
    event EventHandler? ApplyFilterClick;
    event EventHandler? ViewLoaded;
    event EventHandler? ViewClosed;


    void SetUsers(List<UserDto>? users);
    void SetRoles(List<RolesDto>? roles);
    void DisplayErrors(List<string> errores);

}
