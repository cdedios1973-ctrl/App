using System;

namespace ERP.Application.Authentication.Nas;

internal sealed record class NasAccessInfo
{
    internal string RootPath { get; init; }
    internal bool CanRead { get; init; }
    internal bool CanWrite { get; init; }

    public NasAccessInfo(string rootPath, bool canRead, bool canWrite) 
    {
        RootPath = rootPath;
        CanRead = canRead;
        CanWrite = canWrite;
    }
}
