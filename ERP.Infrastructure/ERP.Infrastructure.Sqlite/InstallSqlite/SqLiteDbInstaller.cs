using ERP.Application.Interfaces.Persistence;
using ERP.Domain.Entity.AppConfig;
using ERP.Domain.Events;
using ERP.Domain.Interfaces.Security;
using Microsoft.Data.Sqlite;
using System;
using System.Data;

namespace ERP.Infrastructure.Sqlite.Installation;

internal sealed class SqLiteDbInstaller : ICreateRepository
{
    private const string CREATE_DDBB_ERROR = "<-  ->";
    private readonly IDatabaseConfig _databaseConfig;
    private readonly IEnvironmentContext _environmentContext;
    private IAppMessageHandler _messageHandler;

    /*
    private readonly IFileSystemChecker _fileSystemChecker;

    public SqLiteDbInstaller(IConnectionStringService connectionString, IEnvironmentContext environmentContext, IFileSystemChecker fileSystemChecker) 
    {
        ArgumentNullException.ThrowIfNull(connectionString);
        ArgumentNullException.ThrowIfNull(environmentContext);
        ArgumentNullException.ThrowIfNull(fileSystemChecker);

        this._connectionString = connectionString;
        this._environmentContext = environmentContext;
        this._fileSystemChecker = fileSystemChecker;
    }
    */

    //(1)Conecction string, (2)Security, (3)path to scripts, (4)messagehandler
    public SqLiteDbInstaller(IDatabaseConfig databaseConfig, IEnvironmentContext environmentContext, IAppMessageHandler messageHandler)
    {
        ArgumentNullException.ThrowIfNull(databaseConfig);
        ArgumentNullException.ThrowIfNull(environmentContext);
        ArgumentNullException.ThrowIfNull(messageHandler);

        this._databaseConfig = databaseConfig;
        this._environmentContext = environmentContext;
        this._messageHandler = messageHandler;
    }

    public bool SQLiteCreate(string fullPath)
    {

        this._messageHandler.updateStatus("SQLite", "Comprobacion inicial de parametros", "OK");

        if (string.IsNullOrEmpty(this._environmentContext.GetMachineIdentity()))
            throw new UnauthorizedAccessException(nameof(this._environmentContext));

        ArgumentException.ThrowIfNullOrWhiteSpace(fullPath);

        //this._messageHandler.UpdateStatus("SETUP", "Creando archivo SQLite...", "OK");
        // TODO : Abrir los scripts con reader...
        try
        {
            var builder = new SqliteConnectionStringBuilder(this._databaseConfig.ConnectionStrings.SqliteConnectionString)
            {
                DataSource = fullPath,
                Mode = SqliteOpenMode.ReadWriteCreate
            };

            using var connection = new SqliteConnection(builder.ConnectionString);

            this._messageHandler.updateStatus("SQLite", "Base de datos creada, comprobando conexión...", "OK");

            connection.Open();

            // TODO : Tablas y semillas (Transaccion)



            this._messageHandler.updateStatus("SQLite", "Comprobacion finalizada...", "OK");

            return true;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"{CREATE_DDBB_ERROR} Error al crear la base de datos en '{fullPath}'.", ex);
        }
    }

    /*
    internal bool SQLiteCreateTables()
    {
        bool ok = true;
        try
        {
            List<(string, string)> schemas = _appDBSchema.GetTableSchemas(DataBaseType.SqLite);
            List<(string, string)> tableData = _appDBSchema.GetTableData();

            setInitData(schemas, "Creating");
            setInitData(tableData, "Populating");
        }
        catch (Exception ex)
        {
            ok = false;
            throw new Exception(_dbName + " error: " + ex.Message);
        }
        return ok;
    }

    private void setInitData(List<(string, string)> data, string title)
    {
        if (data.Count > 0)
        {
            SqliteCommand SqLitecmd;
            using (SqliteConnection SqLiteconn = new SqliteConnection(_appDDBBConfig.GetConnectionString))
            {
                try
                {
                    SqLiteconn.Open();
                    foreach ((string, string) dat in data)
                    {
                        SqLitecmd = new SqliteCommand(dat.Item2, SqLiteconn);
                        SqLitecmd.ExecuteNonQuery();
                        messageHandler.updateStatus(MESSAGE_SENDER, title + " table [" + dat.Item1 + "]", "done");
                    }
                }
                finally
                {
                    SqLiteconn.Close();
                }
            }
        }
    }
    */
}
