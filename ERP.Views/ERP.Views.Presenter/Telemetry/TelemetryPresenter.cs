using System;
using System.Threading.Tasks;
using ERP.Application.Services;
using ERP.Application.Services.Database;
using ERP.Domain.Events;
using ERP.Views.Presenter.Interfaces;

namespace ERP.Views.Presenter.Telemetry;

internal sealed class TelemetryPresenter
{
    private readonly ITelemetryView _telemetry;
    private readonly IDatabaseService _databaseService;
    private readonly IAppStatusNotifier _statusNotifier;
    private bool _databaseExists;

    private readonly TaskCompletionSource<bool> _readyTcs = new TaskCompletionSource<bool>();
    public Task<bool> ApplicationIsReady() => _readyTcs.Task;

    public TelemetryPresenter(ITelemetryView telemetryView, IDatabaseService databaseService, IAppStatusNotifier statusNotifier) 
    {
        this._telemetry = telemetryView;
        this._databaseService = databaseService;
        this._statusNotifier = statusNotifier;

        this._telemetry.ViewClosed += OnViewClosed;
        this._telemetry.CloseButtonClick += OnCloseButtonClick;
        this._telemetry.CommandKeyPressed += OnCommandKeyPressed;
        this._statusNotifier.StatusNotified += OnStatusNotified;
    }

    private void OnCloseButtonClick(object? sender, EventArgs e)
    {
        ManejarSalidaSolicitada();
    }

    public void Initialize(bool databaseExists)
    {
        _databaseExists = databaseExists;

        if (!_databaseExists)
        {
            this._statusNotifier.NotifyStatus("Config  :", "DBFind Error: No se encuentra la base de datos", "ERROR");
            this._statusNotifier.NotifyStatus("Options :", "  [F2] Instalar base de datos    [F3] Salir", "Waiting");
        }
    }

    private void OnCommandKeyPressed(object? sender, string keyData)
    {
        if (keyData == "F2" && !this._databaseExists)
        {
            InitializeDemoDatabase();
            return;
        }

        if (keyData == "F3" || keyData == "Escape")
        {
            ManejarSalidaSolicitada();
            return;
        }

        if ((keyData == "F2" || keyData == "Enter") && this._databaseExists)
        {
            _telemetry.Ocultar();
            _readyTcs.TrySetResult(true); // Desbloquea el Main
        }
    }

    private void ManejarSalidaSolicitada()
    {
        if (_telemetry.SolicitarConfirmacion("¿Seguro que desea finalizar la aplicación?", "Finalizar"))
        {
            _telemetry.Cerrar();
            _readyTcs.TrySetResult(false);
        }
    }

    private void OnStatusNotified(object? sender, StatusNotifiedEventArgs args)
    {
        if (string.IsNullOrWhiteSpace(args.Sender) && string.IsNullOrWhiteSpace(args.Message))
        {
            this._telemetry.ShowMessage(string.Empty);
            return;
        }
        string msg = $"[{args.TimeReached}] {args.Sender} {args.Message} : [{args.Status}]";
        this._telemetry.ShowMessage(msg);
    }

    private async void InitializeDemoDatabase()
    {
        if (!this._databaseExists)
        {
            try
            {
                this._databaseExists = await Task.Run(() => this._databaseService.DatabaseCreate());

                if (this._databaseExists)
                {
                    this._statusNotifier.NotifyStatus("", "", "");
                    this._statusNotifier.NotifyStatus("Proceso : ", "[F2] Iniciar el Login    [F3] Salir", "Waiting");
                }
            }
            catch (BusinessRuleException exception)
            {
                this._statusNotifier.NotifyStatus("SQLite  : ", exception.Message, "ERROR");
                this._statusNotifier.NotifyStatus("Options : ", "[F2] Instalar base de datos    [F3] Salir", "Waiting");
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

    private void OnViewClosed(object? sender, EventArgs e)
    {
        this._statusNotifier.StatusNotified -= OnStatusNotified;
        this._telemetry.CommandKeyPressed -= OnCommandKeyPressed;
        this._telemetry.CloseButtonClick -= OnCloseButtonClick;
        this._telemetry.ViewClosed -= OnViewClosed;
    }
}
