using System;

using ERP.Application.Interfaces.LoginService;
using ERP.Application.Services;
using ERP.Domain.Queries;
using ERP.Views.Presenter.Interfaces;

/// <summary>
/// Presnter: Layer responsible for communicating view requests to Application calls
/// </summary>
namespace ERP.Views.Presenter.Login;

internal sealed class LoginPresenter
{
    private readonly ILoginView _view;
    private readonly ILoginService _loginService;

    public LoginPresenter(ILoginView view, ILoginService loginservice) 
    { 
        this._view = view;
        this._loginService = loginservice;

        this._view.LoginClick += OnLoginClick;
        this._view.CloseClick += (s, e) => this._view.CloseWindow();
    }

    private void OnLoginClick(object? sender, EventArgs e)
    {
        var dto = new UserLoginQueryDto(_view.User, _view.Pass);
        try
        {
            this._loginService.Execute(dto);
            this._view.CloseWindow();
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
}
