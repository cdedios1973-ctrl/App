using ERP.Application.Interfaces.Persistence;
using ERP.Domain.Entity.AppConfig;
using ERP.Domain.Interfaces.Config;
using ERP.Domain.Interfaces.Files;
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
    private readonly IFileSystemChecker _fileSystemChecker;

    /*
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
    public SqLiteDbInstaller(IDatabaseConfig databaseConfig, IEnvironmentContext environmentContext, IFileSystemChecker fileSystemChecker)
    {
        ArgumentNullException.ThrowIfNull(databaseConfig);
        ArgumentNullException.ThrowIfNull(environmentContext);
        ArgumentNullException.ThrowIfNull(fileSystemChecker);

        this._databaseConfig = databaseConfig;
        this._environmentContext = environmentContext;
        this._fileSystemChecker = fileSystemChecker;
    }

    public bool SQLiteCreate()
    {
        if (string.IsNullOrEmpty(this._environmentContext.GetMachineIdentity()))
            throw new UnauthorizedAccessException(nameof(this._environmentContext));

        bool ok = true;
        //SqliteConnection conn = new SqliteConnection();
        try
        {
            // Rompo SOLID. : Preguntar al Servicio si existe la base de datos.
            if (!this._fileSystemChecker.FileExists(this._databaseConfig.LocalDatabasePath, this._databaseConfig.DatabaseName))
            {
                File.WriteAllBytes(this._databaseConfig.DatabaseName, new byte[0]);
                //conn.ConnectionString = this._connectionString.GetConnectionString();  //_appDDBBConfig.GetConnectionString; // already got service for cnnstring...
                //conn.Open();
                using var connection = new SqliteConnection(this._databaseConfig.ConnectionStrings.SqliteConnectionString);
                connection.Open();

                // Aqui puedo crear las tablas y las semillas.

                connection.Close();
            }
        }
        catch
        {
            ok = false;
        }
        finally
        {
            //if (conn.State != ConnectionState.Closed)
            //    conn.Close();
            if (ok == false)
                throw new Exception(CREATE_DDBB_ERROR + " AppDb"); // create const
        }
        return ok;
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
