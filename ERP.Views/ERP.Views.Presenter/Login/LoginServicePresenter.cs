using System;

using ERP.Application.Interfaces.LoginService;
using ERP.Application.Services;
using ERP.Domain.Interfaces.Security;
using ERP.Domain.Queries;
using ERP.Views.Presenter.Interfaces;

/// <summary>
/// Presnter: Layer responsible for communicating view requests to Application calls
/// </summary>
namespace ERP.Views.Presenter.Login;

internal sealed class LoginServicePresenter
{
    private readonly IEnvironmentContext _environmentContext;
    private readonly ILoginServiceView _view;
    private readonly ILoginService _loginService;

    public event EventHandler? SystemLoginSuccess;

    public LoginServicePresenter(IEnvironmentContext environmentContext, ILoginServiceView view, ILoginService loginservice)
    { 
        if(environmentContext == null )
            throw new UnauthorizedAccessException(nameof(environmentContext));

        this._environmentContext = environmentContext;
        this._view = view;
        this._loginService = loginservice;
        this._view.LoginButtonClick += OnLoginButtonClick;
        this._view.CloseButtonClick += OnCloseButtonClick;
        this._view.ViewClosed += OnViewClosed; 
    }

    private void OnLoginButtonClick(object? sender, EventArgs e)
    {
        var dto = new UserLoginQueryDto(_view.User, _view.Pass);
        try
        {
            // TODO : Si ISessionContext = ok (avisar al manager por el evento SystemLoginSuccess).
            this._loginService.Execute(dto);
            SystemLoginSuccess?.Invoke(this, EventArgs.Empty);
        }
        catch (BusinessRuleException ex)
        {
            this._view.DisplayErrors(new List<string> { ex.Message });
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
