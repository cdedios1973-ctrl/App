using ERP.Application.Services;
using ERP.Application.Services.Database;
using ERP.Domain.Entity.AppConfig;
using ERP.Domain.Events;
using ERP.Domain.Interfaces.Files;
using ERP.Views.Presenter.Interfaces;
using System;
using System.Threading.Tasks;

namespace ERP.Views.Presenter.SystemMonitor;

internal sealed class SystemMonitorPresenter
{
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
            this._statusNotifier.NotifyStatus("Opciones :", " [F2] Instalar base de datos    [F3] Salir", "Waiting");
        }
        else 
        {
            this._statusNotifier.NotifyStatus("Starting :", "  Todos los parámetros de inicio correctos. ", "OK");
            this._statusNotifier.NotifyStatus("Opciones :", "  [F3] Iniciar Sesión           [F3] Salir", "Waiting");
        }
    }

    private async void InitializeDemoDatabase()
    {
        if (!this._repositoryExists)
        {
            string msg = "";
            try
            {
                this._repositoryExists = await Task.Run(() => this._databaseService.DatabaseCreate());
            }
            catch (BusinessRuleException exception)
            {
                msg = exception.Message;
            }
            catch (Exception ex)
            {
                msg= ex.Message;
            }
            this._statusNotifier.NotifyStatus("SQLite  : ", msg, "ERROR");
            this._statusNotifier.NotifyStatus("Opciones :", " [F2] Instalar base de datos    [F3] Salir", "Waiting");
        }
    }

    // TODO : Revisar...
    private void OnCommandKeyPress(object? sender, string keyData)
    {
        if (keyData == "F2" && !this._repositoryExists)
        {
            this.InitializeDemoDatabase();
            return;
        }
        if ((keyData == "F2" || keyData == "Enter") && this._repositoryExists)
        {
            //_telemetry.Ocultar();
            //_readyTcs.TrySetResult(true); // Desbloquea el Main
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
