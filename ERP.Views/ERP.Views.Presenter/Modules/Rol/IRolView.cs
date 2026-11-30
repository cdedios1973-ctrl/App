using System;
using System.Collections.Generic;
using ERP.Application.Modules.Rol;

namespace ERP.Views.Presenter.Modules.Rol;

public interface IRolView
{
    // Filtros
    //string FilterName { get; }

    // Campos del formulario
    long Role_Id { get; set; }
    string Role_Name { get; set; }
    string Description { get; set; }

    RolesDto? SelectedRole { get; }

    event EventHandler? SaveClick;
    event EventHandler? DeleteClick;
    //event EventHandler? ApplyFilterClick;
    event EventHandler? ViewLoaded;
    event EventHandler? ViewClosed;

    void SetRoles(List<RolesDto>? roles);
    void DisplayErrors(List<string> errores);

}
