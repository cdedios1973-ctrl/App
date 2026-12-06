using System;
using System.Collections.Generic;

using ERP.Application.Modules.Nas;
using ERP.Application.Modules.Rol;
using ERP.Application.Modules.Users;

namespace ERP.Views.Presenter.Modules.Users;

// TODO : Crear interface para el NAS.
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

    event EventHandler? SaveClick;
    event EventHandler? DeleteClick;
    event EventHandler? ApplyFilterClick;
    event EventHandler? ViewLoaded;
    event EventHandler? ViewClosed;
    event EventHandler? UserDoubleClick; // <--

    void SetUsers(List<UserDto>? users);
    void SetRoles(List<RolesDto>? roles);
    void SetNasDocuments(List<NasDocumentDto> documents); // <--
    void DisplayErrors(List<string> errores);

}
