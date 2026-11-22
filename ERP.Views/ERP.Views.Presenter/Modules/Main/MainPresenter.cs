using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Microsoft.Extensions.DependencyInjection;

using ERP.Views.Presenter.Modules.Users;

namespace ERP.Views.Presenter.Modules.Main;

public sealed class MainPresenter : IDisposable
{
    private readonly IMainView _view;
    private readonly IServiceScopeFactory _scopeFactory;

    // Guarda los módulos abiertos: Clave -> (Scope, Título para cabecera)
    private readonly Dictionary<string, (IServiceScope Scope, string Title)> _openModules = new();
    private string? _activeModuleKey;

    public MainPresenter(IMainView view, IServiceScopeFactory scopeFactory)
    {
        _view = view ?? throw new ArgumentNullException(nameof(view));
        _scopeFactory = scopeFactory ?? throw new ArgumentNullException(nameof(scopeFactory));

        _view.OpenModuleRequested += OnOpenModuleRequested;
        _view.ActivateModuleRequested += OnActivateModuleRequested;
        _view.CloseActiveModuleRequested += OnCloseActiveModuleRequested;
        _view.CloseApplicationRequested += OnCloseApplicationRequested;

        // Vista inicial por defecto
        OpenOrActivateModule("DASHBOARD", "Dashboard");
    }

    private void OnOpenModuleRequested(object? sender, string moduleKey)
    {
        string title = moduleKey.ToUpper() switch
        {
            "DASHBOARD" => "Dashboard",
            "USERS" => "Usuarios",
            _ => moduleKey
        };

        OpenOrActivateModule(moduleKey.ToUpper(), title);
    }

    private void OnActivateModuleRequested(object? sender, string moduleKey)
    {
        if (_openModules.TryGetValue(moduleKey, out var moduleInfo))
        {
            _activeModuleKey = moduleKey;
            _view.ShowModuleView(moduleKey);
            _view.UpdateHeader("Inicio", moduleInfo.Title);
        }
    }

    private void OpenOrActivateModule(string moduleKey, string title)
    {
        // Si NO está abierto, creamos su Scope y resolvemos Vista + Presenter
        if (!_openModules.ContainsKey(moduleKey))
        {
            var scope = _scopeFactory.CreateScope();
            object viewInstance = ResolveModule(moduleKey, scope.ServiceProvider);

            _openModules[moduleKey] = (scope, title);
            _view.AddModuleView(moduleKey, title, viewInstance);
        }

        // Lo activamos en pantalla
        _activeModuleKey = moduleKey;
        _view.ShowModuleView(moduleKey);
        _view.UpdateHeader("Inicio", title);
    }

    private static object ResolveModule(string moduleKey, IServiceProvider sp)
    {
        return moduleKey switch
        {
            "USERS" => InitializeUsersModule(sp),
            // "DASHBOARD" => sp.GetRequiredService<IDashboardView>(),
            _ => throw new NotSupportedException($"Módulo no registrado: {moduleKey}")
        };
    }

    private static object InitializeUsersModule(IServiceProvider sp)
    {
        var view = sp.GetRequiredService<IUsersView>();
        _ = sp.GetRequiredService<UsersPresenter>(); // Se instancia y engancha los eventos a 'view'
        return view;
    }

    private void OnCloseActiveModuleRequested(object? sender, EventArgs e)
    {
        // Nunca cerramos el Dashboard ni si no hay nada activo
        if (string.IsNullOrEmpty(_activeModuleKey) || _activeModuleKey == "DASHBOARD")
            return;

        string keyToClose = _activeModuleKey;

        if (_openModules.TryGetValue(keyToClose, out var moduleInfo))
        {
            _view.RemoveModuleView(keyToClose);
            moduleInfo.Scope.Dispose(); // Destruye UserControl + Presenter + Repositorios Scoped
            _openModules.Remove(keyToClose);
        }

        // Volvemos al último módulo abierto
        var nextModule = _openModules.Keys.LastOrDefault();
        if (nextModule != null)
        {
            OnActivateModuleRequested(this, nextModule);
        }
    }

    private void OnCloseApplicationRequested(object? sender, EventArgs e)
    {
        if (_view.ConfirmAction("¿Seguro que desea salir de la aplicación?", "Salir"))
        {
            _view.CloseMainForm();
        }
    }

    public void Dispose()
    {
        _view.OpenModuleRequested -= OnOpenModuleRequested;
        _view.ActivateModuleRequested -= OnActivateModuleRequested;
        _view.CloseActiveModuleRequested -= OnCloseActiveModuleRequested;
        _view.CloseApplicationRequested -= OnCloseApplicationRequested;

        foreach (var module in _openModules.Values)
            module.Scope.Dispose();

        _openModules.Clear();
    }
}
