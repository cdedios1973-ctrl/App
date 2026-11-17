using System;

using ERP.Application.Services;
using ERP.Application.Services.Database;
using ERP.Domain.Events;
using ERP.Views.Presenter.Interfaces;

namespace ERP.Views.Presenter.Telemetry;

internal sealed class TelemetryPresenter
{
    private readonly ITelemetryView     _telemetry;
    private readonly IDatabaseService   _databaseService;
    private readonly IAppMessageHandler _appMessageHandler;
    private bool                        _databaseExists;

    private readonly TaskCompletionSource<bool> _readyTcs = new TaskCompletionSource<bool>();

    public TelemetryPresenter(ITelemetryView telemetryView, 
        IDatabaseService databaseService, 
        IAppMessageHandler appMessageHandler) 
    {
        this._telemetry = telemetryView;
        this._databaseService = databaseService;

        this._telemetry.CloseButtonClick += (s, e) =>
        {
            _readyTcs.TrySetResult(false); // Avisar a Main() que no siga
            telemetryView.CloseApplication();
        };

        this._telemetry.CommandKeyPressed += OnCommandKeyPressed;

        this._appMessageHandler = appMessageHandler;
        this._appMessageHandler.UpdateStatus += OnAppStatusUpdated;
    }

    public Task<bool> ApplicationIsReady() => _readyTcs.Task;

    private void OnCommandKeyPressed(object? sender, string keyData)
    {
        if (keyData == "F2" && !this._databaseExists)
        {
            InitializeDemoDatabase();
            return;
        }
        if (keyData == "F3" || keyData == "Escape")
        {
            _readyTcs.TrySetResult(false); // Avisar a Main() , abortando
            _telemetry.CloseApplication();
            return;
        }

        if ((keyData == "F2" || keyData == "Enter") && this._databaseExists)
            _readyTcs.TrySetResult(true);
    }

    private void OnAppStatusUpdated(object? sender, UpdateStatusEventArgs args)
    {
        if (string.IsNullOrWhiteSpace(args.Sender) && string.IsNullOrWhiteSpace(args.Message))
        {
            this._telemetry.ShowMessage(string.Empty);
            return;
        }

        string msg = $"[{args.TimeReached}] {args.Sender} {args.Message} : [{args.Status}]";
        this._telemetry.ShowMessage(msg);
    }

    public void Initialize(bool databaseExists)
    {
        _databaseExists = databaseExists;

        if (!_databaseExists)
        {
            this._appMessageHandler.updateStatus("Config  :", "DBFind Error: No se encuentra la base de datos", "ERROR");
            this._appMessageHandler.updateStatus("Options :", "  [F2] Instalar base de datos    [F3] Salir", "Waiting");
        }
    }

    private async void InitializeDemoDatabase()
    {
        if (!this._databaseExists)
        {
            try
            {
                // Ejecuta la creación síncrona en segundo plano sin congelar la ventana
                this._databaseExists = await Task.Run(() => this._databaseService.DatabaseCreate());

                if (this._databaseExists)
                {
                    this._appMessageHandler.updateStatus("SETUP", "Base de datos lista.", "DONE", confirmation: true);
                    this._appMessageHandler.updateStatus("", "", "");
                    this._appMessageHandler.updateStatus("Proceso", " [F2] Iniciar el Login    [F3] Salir", "Waiting");
                }
            }
            catch (BusinessRuleException exception)
            {
                this._appMessageHandler.updateStatus("SQLite", exception.Message, "ERROR");
                this._appMessageHandler.updateStatus("Options :", "  [F2] Instalar base de datos    [F3] Salir", "Waiting");
            }
        }
    }

    /*
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        // F2: Lanzar instalación (solo si no se está ejecutando ni ha terminado ya)
        if (keyData == Keys.F2 &&) // !_instalando && !_instalacionCompletada && AccionInstalacion != null)
        {
            //_instalando = true;
            EscribirLog("");
            //AccionInstalacion.Invoke();
            //_instalando = false;
            return true;
        }

        // ENTER: Solo deja continuar si la instalación ya terminó
        if (keyData == Keys.Enter) // && _instalacionCompletada)
        {
            this.DialogResult = DialogResult.OK;
            return true;
        }

        // F3 o ESC: Abortar y salir
        if (keyData == Keys.F3 || keyData == Keys.Escape)
        {
            this.DialogResult = DialogResult.Cancel;
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }
    */

}
