using System;
using System.IO;

using ERP.Domain.Interfaces.Files;

namespace ERP.Infrastructure.Services.Files;

internal sealed class LocalFileSystemChecker : IFileSystemChecker, IFileSystemCreator, IFilePathResolver
{
    // IFileSystemChecker
    public bool FileExists(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("La ruta del archivo no puede estar vacía.", nameof(fileName));

        return File.Exists(fileName);
    }

    public bool DirectoryExists(string directoryName)
    {
        if (string.IsNullOrWhiteSpace(directoryName))
            throw new ArgumentException("La ruta del directorio no puede estar vacía.", nameof(directoryName));

        return Directory.Exists(directoryName);
    }

    // IFilePathResolver
    public string ResolveFilePath(string directory, string fileName)
    {
        if (string.IsNullOrWhiteSpace(directory))
            throw new ArgumentException("El directorio no puede estar vacío.", nameof(directory));

        if (string.IsNullOrWhiteSpace(fileName))
            throw new ArgumentException("El nombre del archivo no puede estar vacío.", nameof(fileName));

        return Path.Combine(AppContext.BaseDirectory, directory, fileName);

    }

    // IFileSystemCreator
    public bool DirectoryCreate(string directoryName)
    {
        if (!this.DirectoryExists(directoryName))
        {
            Directory.CreateDirectory(directoryName);
            return true;
        }
        return false;
    }
}

