using System;
using System.Collections.Generic;

namespace ERP.Views.Presenter.Modules.Login;

public interface ILoginServiceView
{
    string User { get; }
    string Pass { get; }

    event EventHandler LoginButtonClick;
    event EventHandler CloseButtonClick;
    event EventHandler? ViewClosed;

    void DisplayErrors(List<string> errores);
    void Login();
    bool CloseFormConfirmation(string message, string title);
    void CloseForm();

}
