using System;

namespace ERP.Application.Common.Interfaces;

public interface IFileSystemService
{
    bool FileExists(string fileName);
    bool DirectoryExists(string directoryName);
    string ResolveFilePath(string directory, string fileName);
    bool DirectoryCreate(string directoryName);
}


