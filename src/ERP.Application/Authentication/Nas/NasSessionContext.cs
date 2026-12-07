using System;

using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Authentication.Nas;

public sealed class NasSessionContext(ISessionContext sessionContext) : INasSessionContext
{
    private NasAccessInfo? _nasAccess;
    private string? _authToken;

    public bool HasAccess => sessionContext.IsAuthenticated && _nasAccess != null;
    public bool CanRead => HasAccess && _nasAccess!.CanRead;
    public bool CanWrite => HasAccess && _nasAccess!.CanWrite;
    public void SetNasPermissions(string rootPath, bool canRead, bool canWrite)
    {
        sessionContext.EnsureAuthenticated();
        this._nasAccess = new NasAccessInfo(rootPath, canRead, canWrite);
    }
    public void Clear() 
    { 
        this._nasAccess = null; 
        this._authToken = null;
    } 

    public string GetRootPath() => this._nasAccess?.RootPath ?? string.Empty;
    public string? GetAuthToken() => this._authToken;

    public void EnsureReadAccess()
    {
        sessionContext.EnsureAuthenticated();
        if (!CanRead)
            throw new UnauthorizedAccessException("Sin permisos de lectura en el NAS.");
    }

    public void EnsureWriteAccess()
    {
        sessionContext.EnsureAuthenticated();
        if (!CanWrite)
            throw new UnauthorizedAccessException("Sin permisos de escritura en el NAS.");
    }

    public void SetAuthToken(string token)
    {
        if(!string.IsNullOrEmpty(token))
            this._authToken = token;
    }
    /*
    public string? GetAuthToken()
    {
        if( string.IsNullOrWhiteSpace(this._authToken))
            throw new UnauthorizedAccessException("Sin permisos de escritura en el NAS.");

        return this._authToken;
    }
    */
}
