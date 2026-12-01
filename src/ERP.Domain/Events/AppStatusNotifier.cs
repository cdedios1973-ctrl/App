using System;

namespace ERP.Domain.Events;

public sealed class StatusNotifiedEventArgs : EventArgs
{
    public string Sender { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Status { get ; set; } = string.Empty;
    public bool Confirmation { get; set; } = false;
    public DateTime TimeReached { get; set; }
}

public class AppStatusNotifier : IAppStatusNotifier
{
    public event EventHandler<StatusNotifiedEventArgs>? StatusNotified;

    public void NotifyStatus(string sender, string message, string status, bool confirmation = false)
    {
        var data = new StatusNotifiedEventArgs();

        data.Sender = sender;
        data.Message = message;
        data.Status = status;
        data.TimeReached = DateTime.Now;
        data.Confirmation = confirmation;

        OnStatusNotified(data);
    }

    protected virtual void OnStatusNotified(StatusNotifiedEventArgs e)
    {
        StatusNotified?.Invoke(this, e);
    }
}


