using ERP.Application.Auth;
using ERP.Application.Interfaces.LoginService;
using ERP.Application.Services;
using ERP.Domain.Queries;
using ERP.Views.Presenter.Interfaces;
using System;

/// <summary>
/// Layer responsible for communicating view requests to logic calls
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

        _view.LoginClick += OnLoginClick;
        _view.CerrarClick += (s, e) => _view.CerrarAplicacion();
        _view.MinimizarClick += (s, e) => _view.MinimizarVentana();
    }

    private void OnLoginClick(object? sender, EventArgs e)
    {
        var dto = new UserLoginQueryDto(_view.Usuario, _view.Password);
        try
        {
            _loginService.Execute(dto);
            _view.CerrarConExito();
        }
        catch (BusinessRuleException ex)
        {
            //_view.MostrarErrores(ex.Message, "Validación"); //, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            _view.MostrarErrores(new List<string> { "Error inesperado: " + ex.Message });
        }

    }
}
