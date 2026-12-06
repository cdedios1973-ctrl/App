using System;

using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Authentication.Nas;

public sealed class NasSessionContext(ISessionContext sessionContext) : INasSessionContext
{
    private NasAccessInfo? _nasAccess;
    public bool HasAccess => sessionContext.IsAuthenticated && _nasAccess != null;
    public bool CanRead => HasAccess && _nasAccess!.CanRead;
    public bool CanWrite => HasAccess && _nasAccess!.CanWrite;
    public void SetNasPermissions(string rootPath, bool canRead, bool canWrite)
    {
        sessionContext.EnsureAuthenticated();
        _nasAccess = new NasAccessInfo(rootPath, canRead, canWrite);
    }
    public void Clear() => _nasAccess = null;

    public string GetRootPath() => _nasAccess?.RootPath ?? string.Empty;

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
}
