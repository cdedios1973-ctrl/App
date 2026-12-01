using System;
using ERP.Application.Common.Interfaces;
using ERP.Application.DemoSetup.Repository;
using ERP.Domain.Interfaces.Authentication;
using ERP.Domain.Entity.AppConfig;

namespace ERP.Application.DemoSetup.Service;

public class DatabaseService : IDatabaseService
{
    private readonly IEnvironmentContext _environmentContext;
    private readonly ICreateRepository _createRepository;
    private readonly IFileSystemService _fileSystemService;
    private readonly IDatabaseConfig _databaseConfig;

    public DatabaseService(IEnvironmentContext environmentContext, IFileSystemService fileSystemService, 
        IDatabaseConfig databaseConfig, ICreateRepository createRepository)
    {
        this._environmentContext = environmentContext ?? throw new ArgumentNullException(nameof(environmentContext));
        this._createRepository = createRepository ?? throw new ArgumentNullException(nameof(createRepository));
        this._fileSystemService = fileSystemService ?? throw new ArgumentNullException(nameof(fileSystemService));
        this._databaseConfig = databaseConfig ?? throw new ArgumentNullException(nameof(databaseConfig));
    }

    public bool DatabaseCreate()
    {
        if (string.IsNullOrWhiteSpace(this._environmentContext.GetMachineIdentity()))
            throw new UnauthorizedAccessException("No se ha identificado el PC.");

        bool result = false;

        if (!this._fileSystemService.DirectoryExists(this._databaseConfig.LocalDatabasePath))
            this._fileSystemService.DirectoryCreate(this._databaseConfig.LocalDatabasePath);

        string fullPath = this._fileSystemService.ResolveFilePath(this._databaseConfig.LocalDatabasePath, this._databaseConfig.DatabaseName);
        if (!this._fileSystemService.FileExists(fullPath))
            result = this._createRepository.SQLiteCreate(fullPath);

        return result;
    }
}
