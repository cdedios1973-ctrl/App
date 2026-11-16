using System;

namespace ERP.Domain.Interfaces.Files;

public interface IFileSystemChecker
{
    bool FileExists(string path);
    bool FileExists(string directory, string fileName);
    bool DirectoryExists(string path);
}
