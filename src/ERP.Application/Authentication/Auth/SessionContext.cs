using System;

/// <summary>
/// 
/// </summary>

using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Authentication.Auth;

public sealed class SessionContext : ISessionContext
{
    private AuthUser? _currentUser;

    public bool IsAuthenticated 
    { get { return (this._currentUser != null); } }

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

    public void EnsureAuthenticated()
    {
        if (!IsAuthenticated)
            throw new UnauthorizedAccessException("Identidad de máquina o usuario no válida para realizar la consulta.");
    }
}

