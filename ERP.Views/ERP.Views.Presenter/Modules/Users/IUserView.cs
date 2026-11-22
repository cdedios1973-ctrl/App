using System;
using System.Collections.Generic;
using ERP.Application.Modules.Users;

namespace ERP.Views.Presenter.Modules.Login;

public interface IUserView
{
    //string User { get; }
    //string Pass { get; }

    event EventHandler SaveClick;
    event EventHandler CloseClick;
    event EventHandler? ViewClosed;

    void Insert(UserDto userDto);
    void Update(UserDto userDto);
    void Delete(UserDto userDto);

    void DisplayErrors(List<string> errores);
    void Login();
    //bool CloseFormConfirmation(string message, string title);
    void CloseForm();

}
