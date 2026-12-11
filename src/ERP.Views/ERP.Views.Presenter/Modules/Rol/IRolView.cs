using System;
using System.Collections.Generic;
using ERP.Application.Modules.MasterData.Rol;

namespace ERP.Views.Presenter.Modules.Rol;

public interface IRolView
{
    long RolId { get; set; }
    string RolName { get; set; }
    string RolDescription { get; set; }
    bool RolNasCanRead { get; set; }
    bool RolNasCanWrite { get; set; }

    RolesDto? SelectedRole { get; }

    event EventHandler? SaveClick;
    event EventHandler? DeleteClick;
    event EventHandler? ViewLoaded;
    event EventHandler? ViewClosed;

    void SetRoles(List<RolesDto>? roles);
    void DisplayErrors(List<string> errores);

}
