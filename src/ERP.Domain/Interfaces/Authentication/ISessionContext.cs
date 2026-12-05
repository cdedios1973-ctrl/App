using System;

namespace ERP.Domain.Interfaces.Authentication;

public interface ISessionContext
{
    bool IsAuthenticated { get; }
    string? GetCurrentMachine();
    string? GetCurrentUserName();
    long GetCurrentUserId();
    void SetUser(long userId, string userName, string machineName, string role);
    void Clear();
    void EnsureAuthenticated();

}
