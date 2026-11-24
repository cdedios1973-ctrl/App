using System;

/// <summary>
/// 
/// </summary>

using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Authentication;

public sealed class SessionContext : ISessionContext
{
    private AuthUser? _currentUser;

    // TODO: sintaxis : public bool IsAuthenticated => _currentUser is not null;
    public bool IsAuthenticated 
    {
        get { return (this._currentUser != null); }
    }

    public void SetUser(long userId, string userName, string machineName, string role)
    {
        _currentUser = new AuthUser(userId, userName, machineName, role);
    }

    public void Clear()
    { 
        this._currentUser = null;
    }

    public long GetCurrentUserId()
    { 
        return this._currentUser?.UserId ?? 0;
    }
    
    public string? GetCurrentUserName()
    { 
        return _currentUser?.UserName ?? string.Empty;
    }
    
    public string? GetCurrentMachine()
    {
        return this._currentUser?.MachineName ?? string.Empty;
    }

}

