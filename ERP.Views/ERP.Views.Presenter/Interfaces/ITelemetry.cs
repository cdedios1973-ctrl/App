using System;

namespace ERP.Views.Presenter.Interfaces;

public interface ITelemetry
{

    event EventHandler CloseButtonClick;

    void ShowMessage(string message);

    void ProcessCommandKey(string keyData);

    //bool DatabaseExist();

    void CloseApplication();

}
