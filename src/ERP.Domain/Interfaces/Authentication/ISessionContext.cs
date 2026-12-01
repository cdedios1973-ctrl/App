using System;

namespace ERP.Domain.Interfaces.Authentication;

public interface ISessionContext
{
    string? GetCurrentMachine();
    string? GetCurrentUserName();
    long GetCurrentUserId();
    bool IsAuthenticated { get; }
    void SetUser(long userId, string userName, string machineName, string role);
    void Clear();
}
