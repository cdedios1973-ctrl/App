using System;
using System.Collections.Generic;

namespace ERP.Views.Presenter.Interfaces;

public interface ILoginView
{
    string User { get; }
    string Pass { get; }

    event EventHandler LoginClick;
    event EventHandler CloseClick;

    void DisplayErrors(List<string> errores);
    void CloseWindow();
    void Login();

}
