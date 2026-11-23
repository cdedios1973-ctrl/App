using System;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Views.Presenter.Modules.Main;

public sealed class MainPresenter : IDisposable
{
    private readonly IMainView _view;
    private readonly List<string> _openedModules = new();
    private string? _activeModule;

    // Eventos de comunicación hacia el Coordinador (ERPManager)
    public event EventHandler<string>? OpenModuleRequested;
    public event EventHandler<string>? CloseModuleRequested;

    public MainPresenter(IMainView view)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));

        _view.OpenModuleRequested += OnViewModuleRequested;
        _view.CloseModuleRequested += OnViewCloseModuleRequested;
        _view.CloseApplicationRequested += OnViewCloseApplicationRequested;
    }

    // Llamado por ERPManager tras suscribirse a los eventos
    public void InitializeDefaultModule()
    {
        OpenOrActivateModule("DASHBOARD");
    }

    private void OnViewModuleRequested(object? sender, string moduleKey)
    {
        if (string.IsNullOrWhiteSpace(moduleKey)) return;
        OpenOrActivateModule(moduleKey.ToUpperInvariant());
    }

    // Orquestador único de apertura y activación
    private void OpenOrActivateModule(string moduleKey)
    {
        // Si NO está abierto, lo registramos y pedimos a ERPManager que lo instancie
        if (!_openedModules.Contains(moduleKey))
        {
            _openedModules.Add(moduleKey);
            OpenModuleRequested?.Invoke(this, moduleKey);
        }

        // Activamos el módulo en la vista (la vista gestiona sus títulos/efectos visuales)
        _activeModule = moduleKey;
        _view.ShowModuleView(moduleKey);
    }

    private void OnViewCloseModuleRequested(object? sender, string moduleKey)
    {
        if (string.IsNullOrEmpty(_activeModule) || _activeModule == "DASHBOARD")
            return;

        string keyToClose = _activeModule;

        if (_openedModules.Remove(keyToClose))
        {
            _view.RemoveModuleView(keyToClose);
            CloseModuleRequested?.Invoke(this, keyToClose);
        }

        // Volvemos al último módulo abierto usando el mismo orquestador
        string? nextModule = _openedModules.LastOrDefault();
        if (nextModule != null)
        {
            OpenOrActivateModule(nextModule);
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
        _view.CloseApplicationRequested -= OnViewCloseApplicationRequested;
        _openedModules.Clear();
    }
}
