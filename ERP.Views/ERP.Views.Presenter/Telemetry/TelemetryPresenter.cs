using ERP.Domain.Entity.AppConfig;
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
        this._telemetry.CloseButtonClick += (s, e) => telemetryView.CloseApplication();

        this._appMessageHandler = appMessageHandler;
        this._appMessageHandler.UpdateStatus += OnAppStatusUpdated;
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
            this._appMessageHandler.updateStatus("Options :", "  [F2] Instalar base de datos    [F3] Salir", "");
        }
    }

    private void CreateDatabaseFile()
    {

        // 5 Verificar que la base de datos existe
        //var fileChecker = this._serviceProvider.GetRequiredService<IFileSystemChecker>();
        //var dbConfig = this._serviceProvider.GetRequiredService<IDatabaseConfig>();

        if (!this._databaseExists)
        {
            // TODO : para sqlite installer <-

            // Servicio de creación/migración de SQLite
            // dbInitializer.InitializeDatabase(); // -> servicio de creacion....

            Thread.Sleep(600);
            this._telemetry.ShowMessage("Config  : DBFind Error: No se encuentra: {dbConfig.DatabaseName}");
            this._telemetry.ShowMessage("Options : [F2] Instalar base de datos    [F3] Salir");
            Thread.Sleep(600);

            this._telemetry.ShowMessage("SQLite : Generando tabla Usuarios...             [OK]");
            Thread.Sleep(700);
            this._telemetry.ShowMessage("SQLite : Generando tabla Configuracion...        [OK]");
            Thread.Sleep(500);
            this._telemetry.ShowMessage("SEED   : Creando usuario ADMIN por defecto...    [OK]");
            Thread.Sleep(600);
            this._telemetry.ShowMessage("SETUP  : Base de datos lista.                    [DONE]");

            /*
            messageHandler.updateStatus("Config  :", $"DBFind Error: No se encuentra: {dbConfig.DatabaseName}", "ERROR");
            messageHandler.updateStatus("Options :", $"  [F2] Instalar base de datos    [F3] Salir", "");
            // TODO : Añadir panel con opciones

            messageHandler.updateStatus("SETUP", "Creando archivo SQLite...", "OK");
            Thread.Sleep(600);
            messageHandler.updateStatus("SQLite", "Generando tabla Usuarios...", "OK");
            Thread.Sleep(700);
            messageHandler.updateStatus("SQLite", "Generando tabla Configuracion...", "OK");
            Thread.Sleep(500);
            messageHandler.updateStatus("SEED", "Creando usuario ADMIN por defecto...", "OK");
            Thread.Sleep(600);
            messageHandler.updateStatus("SETUP", "Base de datos lista.", "DONE", confirmation: true);
            */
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
