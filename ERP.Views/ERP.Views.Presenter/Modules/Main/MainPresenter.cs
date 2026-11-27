using System;
using System.Collections.Generic;
using ERP.Application.Modules.Users.Service;

namespace ERP.Views.Presenter.Modules.Main;

public sealed class MainPresenter : IDisposable
{
    private readonly IMainView _view;
    private readonly IUserReadService _userReadService;
    private readonly List<string> _openedModules = new();

    // Eventos hacia el Coordinador (ERPManager)
    public event EventHandler<string>? OpenModuleRequested;
    public event EventHandler<string>? ActivateModuleRequested;
    public event EventHandler<string>? CloseModuleRequested;
    public event EventHandler? MinimizeAllModulesRequested;

    public MainPresenter(IMainView view, IUserReadService userReadService)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _userReadService = userReadService ?? throw new ArgumentNullException(nameof(userReadService));

        _view.OpenModuleRequested += OnViewModuleRequested;
        _view.CloseModuleRequested += OnViewCloseModuleRequested;
        _view.DashboardRequested += OnViewDashboardRequested;
        _view.CloseApplicationRequested += OnViewCloseApplicationRequested;
    }

    private void OnViewModuleRequested(object? sender, string moduleKey)
    {
        if (string.IsNullOrWhiteSpace(moduleKey)) return;

        string key = moduleKey.ToUpperInvariant();

        if (!_openedModules.Contains(key))
        {
            _openedModules.Add(key);
            OpenModuleRequested?.Invoke(this, key);
            _view.UpdateNavigationButtons(_openedModules);
        }
        else
            ActivateModuleRequested?.Invoke(this, key);
    }

    private void OnViewDashboardRequested(object? sender, EventArgs e)
    {
        MinimizeAllModulesRequested?.Invoke(this, EventArgs.Empty);
        _view.ShowDashboard();
    }

    private void OnViewCloseModuleRequested(object? sender, string moduleKey)
    {
        if (string.IsNullOrWhiteSpace(moduleKey)) return;
        CloseModuleRequested?.Invoke(this, moduleKey.ToUpperInvariant());
    }

    // Este método lo llamará ERPManager cuando el Form realmente se cierre (ej. pulsando la X)
    public void NotifyModuleClosed(string moduleKey)
    {
        if (_openedModules.Remove(moduleKey.ToUpperInvariant()))
        {
            _view.UpdateNavigationButtons(_openedModules);
        }
    }

    private void OnViewCloseApplicationRequested(object? sender, EventArgs e)
    {
        if (_view.CloseFormConfirmation("¿Seguro que desea salir de la aplicación?", "Salir"))
        {
            _view.CloseMainForm();
        }
    }

    public void Dispose()
    {
        _view.OpenModuleRequested -= OnViewModuleRequested;
        _view.CloseModuleRequested -= OnViewCloseModuleRequested;
        _view.DashboardRequested -= OnViewDashboardRequested;
        _view.CloseApplicationRequested -= OnViewCloseApplicationRequested;
        _openedModules.Clear();
    }
}
