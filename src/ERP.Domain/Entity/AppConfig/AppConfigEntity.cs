using System;

/// <summary>
/// POCO con la estructura del archivo de configuracion.
/// </summary>
namespace ERP.Domain.Entity.AppConfig;

public interface IDatabaseConfig
{
    public ConnectionStringsConfig ConnectionStrings { get; }
    public string DatabaseName { get; }
    public string LocalDatabasePath { get; }
    public string NetworkDatabasePath { get; }
}

public interface IStorageConfig
{
    public string LocalXMLPath { get; }
    public string LocalInboxPath { get; }
}

public interface INasConfig
{
    public NasConfig? NasConfiguration { get; }
}

public sealed record class AppConfigEntity : IDatabaseConfig, IStorageConfig, INasConfig
{
    public ConnectionStringsConfig ConnectionStrings { get; init; }
    public string DatabaseName { get; init; }
    public string LocalDatabasePath { get; init; }
    public string NetworkDatabasePath { get; init; }
    public string LocalXMLPath { get; init; }
    public string LocalInboxPath { get; init; }
    public NasConfig? NasConfiguration { get; init; }

    public AppConfigEntity(ConnectionStringsConfig connectionStrings, string databaseName, string localDatabasePath, 
        string networkDatabasePath, 
        string localXMLPath, string localInboxPath,
        NasConfig? nasConfiguration)
    {
        this.ConnectionStrings = connectionStrings;
        this.DatabaseName = databaseName;
        this.LocalDatabasePath = localDatabasePath;
        this.NetworkDatabasePath = networkDatabasePath;
        this.LocalXMLPath = localXMLPath;
        this.LocalInboxPath = localInboxPath;
        this.NasConfiguration = nasConfiguration;
    }
}

public sealed record class ConnectionStringsConfig
{
    public string SqliteConnectionString { get; init; }

    public ConnectionStringsConfig(string connectionString)
    {
        this.SqliteConnectionString = connectionString;
    }
}

public sealed record class NasConfig
{
    public string? NasUsername { get; }
    public string? NasPassword { get; }
    public string? NasHttpAddress { get; }

    public NasConfig(string? nasUsername, string? nasPassword, string? nasHttpAddress)
    {
        this.NasUsername = nasUsername;
        this.NasPassword = nasPassword;
        this.NasHttpAddress = nasHttpAddress;
    }
}