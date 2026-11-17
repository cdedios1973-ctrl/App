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
    private AppMessageHandler           _appMessageHandler;
    private bool                        _databaseExists;

    private readonly TaskCompletionSource<bool> _readyTcs = new TaskCompletionSource<bool>();

    public TelemetryPresenter(ITelemetryView telemetryView, IDatabaseService databaseService, AppMessageHandler appMessageHandler) 
    {
        this._telemetry = telemetryView;
        this._databaseService = databaseService;

        this._telemetry.CloseButtonClick += (s, e) =>
        {
            _readyTcs.TrySetResult(false); // Avisar a Main() que no siga
            telemetryView.CloseApplication();
        };

        //this._telemetry.CloseButtonClick += (s, e) => telemetryView.CloseApplication();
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

    private void OnAppStatusUpdated(object? sender, EventArgs e)
    {
        if (e is not UpdateStatusEventArgs args) return;

        string msg = $"[{ args.TimeReached }] { args.Sender } { args.Message } : [{ args.Status }]";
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
                // TODO : Servicio de creación/migración de SQLite <- Voy a procesarlo a traves de logica la creacion de la db.
                // dbInitializer.InitializeDatabase(); // -> servicio de creacion....
                this._databaseExists = this._databaseService.DatabaseCreate();
                if (this._databaseExists == true)
                {
                    this._appMessageHandler.updateStatus("SETUP", "Creando archivo SQLite...", "OK");
                    await Task.Delay(600);
                    this._appMessageHandler.updateStatus("SQLite", "Generando tabla Usuarios...", "OK");
                    await Task.Delay(600);
                    this._appMessageHandler.updateStatus("SQLite", "Generando tabla Configuracion...", "OK");
                    await Task.Delay(600);
                    this._appMessageHandler.updateStatus("SEED", "Creando usuario ADMIN por defecto...", "OK");
                    await Task.Delay(600);
                    await Task.Delay(600);
                    this._appMessageHandler.updateStatus("SETUP", "Base de datos lista.", "DONE", confirmation: true);
                    await Task.Delay(600);
                    this._appMessageHandler.updateStatus("", "", "");
                    await Task.Delay(600);
                    this._appMessageHandler.updateStatus("Proceso", $"Pulse [F2] para iniciar el Login", "Waiting");
                }
            }
            catch (BusinessRuleException exception)
            {
                this._appMessageHandler.updateStatus("SQLite", exception.Message, "ERROR");
                this._appMessageHandler.updateStatus("Options :", "  [F2] Instalar base de datos    [F3] Salir", "Waiting");
            }
            finally
            {
                //_isInstalling = false;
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
