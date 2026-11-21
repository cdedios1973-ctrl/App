using System;
using ERP.Domain.Interfaces.Files;
using ERP.Domain.Interfaces.Authentication;
using ERP.Domain.Entity.AppConfig;
using ERP.Application.DemoSetup.Repository;

namespace ERP.Application.DemoSetup.Service;

public class DatabaseService : IDatabaseService
{
    private readonly IEnvironmentContext _environmentContext;
    private readonly ICreateRepository _createRepository;
    private readonly IFileSystemChecker _fileSystemChecker;
    private readonly IFilePathResolver _filePathResolver;
    private readonly IFileSystemCreator _fileSystemCreator;
    private readonly IDatabaseConfig _databaseConfig;

    public DatabaseService(IEnvironmentContext environmentContext, IFileSystemChecker fileSystemChecker,
        IFilePathResolver filePathResolver, IFileSystemCreator fileSystemCreator,
        IDatabaseConfig databaseConfig, ICreateRepository createRepository)
    {
        this._environmentContext = environmentContext;
        this._createRepository = createRepository;
        this._fileSystemChecker = fileSystemChecker;
        this._filePathResolver = filePathResolver;
        this._fileSystemCreator = fileSystemCreator;
        this._databaseConfig = databaseConfig;
    }

    public bool DatabaseCreate()
    {
        if (string.IsNullOrWhiteSpace(this._environmentContext.GetMachineIdentity()))
            throw new UnauthorizedAccessException("No se ha identificado el PC.");

        bool result = false;

        if (!this._fileSystemChecker.DirectoryExists(this._databaseConfig.LocalDatabasePath))
            this._fileSystemCreator.DirectoryCreate(this._databaseConfig.LocalDatabasePath);

        string fullPath = this._filePathResolver.ResolveFilePath(this._databaseConfig.LocalDatabasePath, this._databaseConfig.DatabaseName);
        if (!this._fileSystemChecker.FileExists(fullPath))
            result = this._createRepository.SQLiteCreate(fullPath);

        return result;
    }
}
