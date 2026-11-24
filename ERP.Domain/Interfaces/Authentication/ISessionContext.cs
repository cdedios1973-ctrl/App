using System;

namespace ERP.Domain.Interfaces.Authentication;

public interface ISessionContext
{
    public string? GetCurrentMachine();
    public string? GetCurrentUserName();
    public long GetCurrentUserId();
    bool IsAuthenticated { get; }
    void SetUser(long userId, string userName, string machineName, string role);
    void Clear();
}
