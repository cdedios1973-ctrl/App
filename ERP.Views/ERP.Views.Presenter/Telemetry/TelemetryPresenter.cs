//using ERP.Domain.Entity.AppConfig;
using ERP.Application.Services;
using ERP.Domain.Events;
using ERP.Views.Presenter.Interfaces;
using System;

namespace ERP.Views.Presenter.Telemetry;

internal sealed class TelemetryPresenter
{
    private readonly ITelemetry _telemetry;
    private AppMessageHandler   _appMessageHandler;
    private bool                _databaseExists;

    public TelemetryPresenter(ITelemetry telemetryView, AppMessageHandler appMessageHandler) 
    {
        this._telemetry = telemetryView;
        this._telemetry.CloseButtonClick += (s, e) => telemetryView.CloseApplication(); // <-
        this._telemetry.CommandKeyPressed += OnCommandKeyPressed; // <-- Suscripción al evento de teclado

        this._appMessageHandler = appMessageHandler;
        this._appMessageHandler.UpdateStatus += OnAppStatusUpdated;
    }

    private void OnCommandKeyPressed(object? sender, string keyData)
    {
        // F2: Instalar base de datos si no existe
        if (keyData == "F2" && !_databaseExists)
        {
            CreateDatabaseFile();
            return;
        }

        // F3 o Escape: Salir de la aplicación
        if (keyData == "F3" || keyData == "Escape")
        {
            _telemetry.CloseApplication();
            return;
        }

        // Enter: Continuar al Login una vez que la base de datos ya está lista
        if (keyData == "Enter" && _databaseExists)
        {
            // Aquí dispararemos el paso al Login
        }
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

    //private void CreateDatabaseFile()
    private async void CreateDatabaseFile()
    {
        if (!this._databaseExists)
        {
            try
            {
                // TODO : Servicio de creación/migración de SQLite <- Voy a procesarlo a traves de logica la creacion de la db.
                // dbInitializer.InitializeDatabase(); // -> servicio de creacion....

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
                this._databaseExists = true;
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
