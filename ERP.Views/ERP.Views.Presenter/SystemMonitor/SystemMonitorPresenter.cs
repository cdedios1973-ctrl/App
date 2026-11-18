using ERP.Application.Services;
using ERP.Application.Services.Database;
using ERP.Domain.Entity.AppConfig;
using ERP.Domain.Events;
using ERP.Domain.Interfaces.Files;
using ERP.Views.Presenter.Interfaces;
using System;
using System.Threading.Tasks;

namespace ERP.Views.Presenter.SystemMonitor;

public sealed class SystemMonitorPresenter
{
    public event EventHandler? ReadyForLogin;

    private readonly ISystemMonitorView _systemMonitor;
    private readonly IFilePathResolver _filePathResolver;
    private readonly IFileSystemChecker _fileSystemChecker;
    private readonly IDatabaseConfig _databaseConfig;
    private readonly IDatabaseService _databaseService;
    private readonly IAppStatusNotifier _statusNotifier;
    private bool _repositoryExists;

    public SystemMonitorPresenter(ISystemMonitorView systemMonitor,
        IFilePathResolver filePathResolver, IFileSystemChecker fileSystemChecker,
        IDatabaseConfig databaseConfig, IDatabaseService databaseService, 
        IAppStatusNotifier statusNotifier)
    {
        this._systemMonitor = systemMonitor;
        this._filePathResolver = filePathResolver;
        this._fileSystemChecker = fileSystemChecker;
        this._databaseConfig = databaseConfig;
        this._databaseService = databaseService;
        this._statusNotifier = statusNotifier;

        //this._systemMonitor.ViewClosed += OnViewClosed;
        this._systemMonitor.CloseButtonClick += OnCloseButtonClick;
        this._systemMonitor.CommandKeyPress += OnCommandKeyPress;
        this._statusNotifier.StatusNotified += OnStatusNotified;

        this.Initialize();
    }

    private void Initialize()
    {
        this._statusNotifier.NotifyStatus("Start...  :", " Inicializando la aplicación... ", "Starting");
        this._statusNotifier.NotifyStatus("", " ", "");
        string file = this._filePathResolver.ResolveFilePath(this._databaseConfig.LocalDatabasePath, this._databaseConfig.DatabaseName);
        
        this._repositoryExists = this._fileSystemChecker.FileExists(file);

        if (!this._repositoryExists)
        {
            this._statusNotifier.NotifyStatus("Config.  :", " No se encuentra la base de datos. ", "ERROR");
            this._statusNotifier.NotifyStatus("Opciones :", " [F1] Instalar base de datos    [F3] Salir", "Waiting");
        }
        else 
        {
            this._statusNotifier.NotifyStatus("Starting :", "  Todos los parámetros de inicio correctos. ", "OK");
            this._statusNotifier.NotifyStatus("Opciones :", "  [F2] Iniciar Sesión           [F3] Salir", "Waiting");
        }
    }

    private async void InitializeDemoDatabase()
    {
        if (!this._repositoryExists)
        {
            try
            {
                this._repositoryExists = await Task.Run(() => this._databaseService.DatabaseCreate());
                if (this._repositoryExists)
                {
                    this._statusNotifier.NotifyStatus("SQLite  : ", "Base de datos instalada correctamente.", "OK");
                    this._statusNotifier.NotifyStatus("Opciones :", "  [F2] Iniciar Sesión           [F3] Salir", "Waiting");
                }
            }
            catch (Exception ex) // Captura BusinessRuleException y Exception
            {
                this._statusNotifier.NotifyStatus("SQLite  : ", ex.Message, "ERROR");
                this._statusNotifier.NotifyStatus("Opciones :", " [F1] Instalar base de datos    [F3] Salir", "Waiting");
            }
        }
    }

    private void OnCommandKeyPress(object? sender, string keyData)
    {
        if (keyData == "F1")
        {
            this.InitializeDemoDatabase();
            return;
        }
        if ((keyData == "F2" || keyData == "Enter") && this._repositoryExists)
        {
            ReadyForLogin?.Invoke(this, EventArgs.Empty); // No cierra el monitor, solo avisa
        }
        if (keyData == "F3" || keyData == "Escape")
        {
            this.CloseFormValidator();
            return;
        }
    }
    private void OnCloseButtonClick(object? sender, EventArgs e)
    {
        this.CloseFormValidator();
    }

    private void CloseFormValidator()
    {
        if (this._systemMonitor.CloseFormConfirmation("¿Seguro que desea finalizar la aplicación?", "Finalizar"))
        {
            this._systemMonitor.CloseFormInstance();
            //this._systemMonitor.TrySetResult(false);
        }
    }

    private void OnStatusNotified(object? sender, StatusNotifiedEventArgs args)
    {
        if (string.IsNullOrWhiteSpace(args.Sender) && string.IsNullOrWhiteSpace(args.Message))
        {
            this._systemMonitor.ShowMessage(string.Empty);
            return;
        }
        string msg = $"[{args.TimeReached}] {args.Sender} {args.Message} : [{args.Status}]";
        this._systemMonitor.ShowMessage(msg);
    }

    private void OnViewClosed(object? sender, EventArgs e)
    {
        this._statusNotifier.StatusNotified -= OnStatusNotified;
        this._systemMonitor.CommandKeyPress -= OnCommandKeyPress;
        this._systemMonitor.CloseButtonClick -= OnCloseButtonClick;
        //this._systemMonitory.ViewClosed -= OnViewClosed;
    }
}
