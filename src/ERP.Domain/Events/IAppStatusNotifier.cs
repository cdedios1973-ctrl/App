using System;

namespace ERP.Domain.Events;

public interface IAppStatusNotifier
{
    event EventHandler<StatusNotifiedEventArgs>? StatusNotified;

    void NotifyStatus(string sender, string message, string status, bool confirmation = false);
}
