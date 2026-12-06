using System;

namespace ERP.Domain.Interfaces.Authentication;

public interface INasSessionContext
{
    bool HasAccess { get; }
    bool CanRead { get; }
    bool CanWrite { get; }

    void SetNasPermissions(string rootPath, bool canRead, bool canWrite);
    void Clear();

    string GetRootPath();
    void EnsureReadAccess();
    void EnsureWriteAccess();

    void SetAuthToken(string token);
    string? GetAuthToken();

}