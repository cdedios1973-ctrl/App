using ERP.Domain.Events;
using ERP.View.Presenter.Interfaces;
using System;

namespace ERP.View.Presenter.Telemetry;

internal sealed class TelemetryPresenter
{
    private readonly ITelemetry _telemetry;
    private AppMessageHandler _appMessageHandler;

    public TelemetryPresenter(ITelemetry telemetryView, AppMessageHandler appMessageHandler) 
    {
        this._telemetry = telemetryView;
        this._telemetry.MinimizeClick += (s, e) => telemetryView.WindowMinimize();

        this._appMessageHandler = appMessageHandler;
    }

}
