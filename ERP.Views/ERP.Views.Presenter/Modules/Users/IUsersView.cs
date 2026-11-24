using System;
using System.Collections.Generic;
using ERP.Application.Modules.Users;

namespace ERP.Views.Presenter.Modules.Users;

public interface IUsersView
{
    // 1. Datos que la Vista expone al Presenter (GET)
    //string User { get; }
    //string Pass { get; }

    // Datos de filtro que el usuario escribió en la UI
    string FilterText { get; }
    bool OnlyActiveUsers { get; }

    UserDto SelectedUser { get; }

    // 2. Eventos que la Vista dispara hacia el Presenter
    event EventHandler SaveClick;
    event EventHandler DeleteClick;
    event EventHandler CloseClick;
    event EventHandler? ViewClosed;
    // Evento que la Vista dispara cuando pulsa el botón "Filtrar"
    event EventHandler ApplyFilterClick;

    // 3. Órdenes que el Presenter envía a la Vista (SET / UI)
    // Método para que el Presenter devuelva los resultados a la tabla/grid
    void SetUsersList(List<UserDto> users);
    void LoadUserForm(UserDto userDto);
    void DisplayErrors(List<string> errores);
    void CloseForm();
}
