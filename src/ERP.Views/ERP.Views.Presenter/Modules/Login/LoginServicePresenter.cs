using System;
using ERP.Application.Authentication.Dto;
using ERP.Application.Authentication.LoginService;
using ERP.Application.Common;
using ERP.Domain.Interfaces.Authentication;
/// <summary>
/// Presnter: Layer responsible for communicating view requests to Application calls
/// </summary>
namespace ERP.Views.Presenter.Modules.Login;

internal sealed class LoginServicePresenter
{
    private readonly IEnvironmentContext _environmentContext;
    private readonly ILoginServiceView _view;
    private readonly ILoginService _loginService;
    public event EventHandler? SystemLoginSuccess;

    public LoginServicePresenter(IEnvironmentContext environmentContext, ILoginServiceView view, ILoginService loginservice)
    { 
        this._environmentContext = environmentContext ?? throw new ArgumentNullException(nameof(environmentContext));
        this._view = view ?? throw new ArgumentNullException(nameof(view));
        this._loginService = loginservice ?? throw new ArgumentNullException(nameof(loginservice));

        this._view.LoginButtonClick += OnLoginButtonClick;
        this._view.CloseButtonClick += OnCloseButtonClick;
        this._view.ViewClosed += OnViewClosed; 
    }

    private void OnLoginButtonClick(object? sender, EventArgs e)
    {
        var dto = new UserLoginQueryDto(_view.User, _view.Pass);
        try
        {
            OperationResult result = this._loginService.Execute(dto);
            if (result.IsSuccess)
                SystemLoginSuccess?.Invoke(this, EventArgs.Empty);
            else
                this._view.DisplayErrors(result.Errors);
        }
        catch (Exception ex)
        {
            this._view.DisplayErrors(new List<string> { "Error inesperado: " + ex.Message });
        }
    }

    private void OnCloseButtonClick(object? sender, EventArgs e)
    {
        this.CloseFormValidator();
    }

    private void CloseFormValidator()
    {
        if (this._view.CloseFormConfirmation("¿Seguro que desea finalizar la aplicación?", "Finalizar"))
            this._view.CloseForm();
    }

    private void OnViewClosed(object? sender, EventArgs e)
    {
        this._view.LoginButtonClick -= OnLoginButtonClick;
        this._view.CloseButtonClick -= OnCloseButtonClick;
        this._view.ViewClosed -= OnViewClosed;
    }

}
