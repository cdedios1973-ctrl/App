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
        this._view = view ?? throw new ArgumentNullException(nameof(view));
        this._userReadService = userReadService ?? throw new ArgumentNullException(nameof(userReadService));

        this._view.OpenModuleRequested += OnViewModuleRequested;
        this._view.CloseModuleRequested += OnViewCloseModuleRequested;
        this._view.DashboardRequested += OnViewDashboardRequested;
        this._view.CloseApplicationRequested += OnViewCloseApplicationRequested;
    }

    private void OnViewModuleRequested(object? sender, string moduleKey)
    {
        if (string.IsNullOrWhiteSpace(moduleKey)) return;

        string key = moduleKey.ToUpperInvariant();

        if (!this._openedModules.Contains(key))
        {
            this._openedModules.Add(key);
            OpenModuleRequested?.Invoke(this, key);
            this._view.UpdateNavigationButtons(this._openedModules);
        }
        else
            ActivateModuleRequested?.Invoke(this, key);
    }

    private void OnViewDashboardRequested(object? sender, EventArgs e)
    {
        MinimizeAllModulesRequested?.Invoke(this, EventArgs.Empty);
        this._view.ShowDashboard();
    }

    private void OnViewCloseModuleRequested(object? sender, string moduleKey)
    {
        if (string.IsNullOrWhiteSpace(moduleKey)) return;
        CloseModuleRequested?.Invoke(this, moduleKey.ToUpperInvariant());
    }

    public void NotifyModuleClosed(string moduleKey)
    {
        if (_openedModules.Remove(moduleKey.ToUpperInvariant()))
            this._view.UpdateNavigationButtons(_openedModules);
    }

    private void OnViewCloseApplicationRequested(object? sender, EventArgs e)
    {
        if (this._view.CloseFormConfirmation("¿Seguro que desea salir de la aplicación?", "Salir"))
            this._view.CloseMainForm();
    }

    public void Dispose()
    {
        this._view.OpenModuleRequested -= OnViewModuleRequested;
        this._view.CloseModuleRequested -= OnViewCloseModuleRequested;
        this._view.DashboardRequested -= OnViewDashboardRequested;
        this._view.CloseApplicationRequested -= OnViewCloseApplicationRequested;
        this._openedModules.Clear();
    }
}
