using System;
using System.IO;
using Microsoft.Extensions.Configuration;
using ERP.Domain.Entity.AppConfig;
using ERP.Domain.Interfaces.Authentication;
using ERP.Application.Common.Interfaces;

namespace ERP.Infrastructure.Services;

// TODO : Añadir las rutas del NAS

internal sealed class ApplicationSettings // <--
{
    private readonly string _appPath = AppContext.BaseDirectory;
    private readonly IFileSystemService _fileSystemService;
    private readonly IEnvironmentContext _environmentContext;

    public ApplicationSettings(IEnvironmentContext environmentContext, IFileSystemService fileSystemService)
    { 
        this._environmentContext = environmentContext ?? throw new ArgumentNullException(nameof(environmentContext));
        this._fileSystemService = fileSystemService ?? throw new ArgumentNullException(nameof(fileSystemService));
    }

    internal AppConfigEntity GetValues()
    {
        if (string.IsNullOrEmpty(this._environmentContext.GetCurrentUserIdentity()))
            throw new UnauthorizedAccessException("Current user has no permission to launch application");

        string filepath = this._fileSystemService.ResolveFilePath(this._appPath, "appsettings.json");

        if (!this._fileSystemService.FileExists(filepath))
            throw new FileNotFoundException("No se encontró el archivo de configuración.", filepath);

        IConfiguration config = new ConfigurationBuilder()
            .SetBasePath(this._appPath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)// reloadOnChange: true
            .Build();

        string connection = GetRequiredSetting(config.GetConnectionString("SqliteConnection"), "SqliteConnection");
        string nasUsername = GetRequiredSetting(config["NasCredentials:Username"], "NasCredentials:Username");
        string nasPassword = GetRequiredSetting(config["NasCredentials:Password"], "NasCredentials:Password");
        string nasHttpAddress = GetRequiredSetting(config["NasCredentials:NasHttpAddress"], "NasCredentials:NasHttpAddress");

        return new AppConfigEntity(
            new ConnectionStringsConfig(connection),
            databaseName        : GetRequiredSetting(config["DatabaseName"], "DatabaseName"),
            localDatabasePath   : GetRequiredSetting(config["LocalDatabasePath"], "LocalDatabasePath"),
            networkDatabasePath : GetRequiredSetting(config["NetworkDatabasePath"], "NetworkDatabasePath"),
            localXMLPath        : GetRequiredSetting(config["LocalXMLPath"], "LocalXMLPath"),
            localInboxPath      : GetRequiredSetting(config["LocalInboxPath"], "LocalInboxPath"),
            new NasConfig(nasUsername, nasPassword, nasHttpAddress)
            );
    }

    private static string GetRequiredSetting(string? value, string keyName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Missing or empty configuration setting: '{keyName}'.");

        return value;
    }
}