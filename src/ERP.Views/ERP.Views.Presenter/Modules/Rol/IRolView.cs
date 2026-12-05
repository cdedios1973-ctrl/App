using System;
using System.Collections.Generic;
using ERP.Application.Modules.Rol;

namespace ERP.Views.Presenter.Modules.Rol;

public interface IRolView
{
    long RoleId { get; set; }
    string RoleName { get; set; }
    string RoleDescription { get; set; }

    RolesDto? SelectedRole { get; }

    event EventHandler? SaveClick;
    event EventHandler? DeleteClick;
    event EventHandler? ViewLoaded;
    event EventHandler? ViewClosed;

    void SetRoles(List<RolesDto>? roles);
    void DisplayErrors(List<string> errores);

}
