using ERP.Domain.Events;
using ERP.Views.Presenter.Interfaces;
using System;

namespace ERP.Views.Presenter.Telemetry;

internal sealed class TelemetryPresenter
{
    private readonly ITelemetry _telemetry;
    private AppMessageHandler _appMessageHandler;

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

        //string hora = args.TimeReached.ToString("HH:mm:ss");
        //this._telemetry.ShowMessage(hora);
        string msg = $"[{ args.TimeReached }] { args.Sender } { args.Message } : [{ args.Status }]";
        this._telemetry.ShowMessage(msg);

        /*
        EscribirLog($"[{hora}] {args.Sender} {args.Message} : [{args.Status}]");
        // Fuerza a Windows Forms a pintar la línea al instante en pantalla
        txtTelemetry.Refresh();

        if (args.Confirmation)
        {
            _instalacionCompletada = true;
            EscribirLog("");
            EscribirLog("Pulse [ENTER] para continuar o [F3] para salir...");
            txtTelemetry.Refresh();
        }
        */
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
