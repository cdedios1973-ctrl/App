using System;

namespace ERP.Domain.Interfaces.Files;

public interface IFileSystemChecker
{
    bool FileExists(string fileName);
    bool DirectoryExists(string directoryName);
}

public interface IFilePathResolver
{
    public string ResolveFilePath(string directory, string fileName);
}

public interface IFileSystemCreator
{
    bool DirectoryCreate(string directoryName);
}

