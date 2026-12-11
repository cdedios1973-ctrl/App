using System;
using System.Data;
using Microsoft.Data.Sqlite;
using ERP.Application.DemoSetup.Repository;
using ERP.Domain.Entity.AppConfig;
using ERP.Domain.Events;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Infrastructure.Sqlite.Installation;

internal sealed class SqLiteDbInstaller : ICreateRepository
{
    private readonly IDatabaseConfig _databaseConfig;
    private readonly IEnvironmentContext _environmentContext;
    private readonly IAppStatusNotifier _statusNotifier;

    public SqLiteDbInstaller(IDatabaseConfig databaseConfig, IEnvironmentContext environmentContext, IAppStatusNotifier statusNotifier)
    {
        this._databaseConfig = databaseConfig ?? throw new ArgumentNullException(nameof(databaseConfig));
        this._environmentContext = environmentContext ?? throw new ArgumentNullException(nameof(environmentContext));
        this._statusNotifier = statusNotifier ?? throw new ArgumentNullException(nameof(statusNotifier));
    }

    public bool SQLiteCreate(string fullPath)
    {
        this._statusNotifier.NotifyStatus("SQLite", "Comprobacion inicial de parametros", "OK");
        if (string.IsNullOrEmpty(this._environmentContext.GetMachineIdentity()))
            throw new UnauthorizedAccessException(nameof(this._environmentContext));

        if(string.IsNullOrWhiteSpace(fullPath))
            throw new ArgumentNullException(nameof(fullPath));

        try
        {
            var builder = new SqliteConnectionStringBuilder(this._databaseConfig.ConnectionStrings.SqliteConnectionString)
            {
                DataSource = fullPath,
                Mode = SqliteOpenMode.ReadWriteCreate
            };

            using var connection = new SqliteConnection(builder.ConnectionString);
            this._statusNotifier.NotifyStatus("SQLite", "Base de datos creada", "OK");
            connection.Open();

            using var transaction = connection.BeginTransaction();

            var schemas = new List<(string Nombre, string Sql)>
            {
                ("Role", ReadResourceScript("000_Table_Roles.sql")),
                ("User", ReadResourceScript("001_Table_User.sql")),
                ("Task", ReadResourceScript("002_Table_Task.sql")),
                ("UserLogin", ReadResourceScript("003_Table_UserLogin.sql")),
                ("UserTasks", ReadResourceScript("004_Table_UserTasks.sql"))
            };
            
            Populate(schemas, connection, transaction);

            // TODO : WARNING : Quitar 'machineId' y el replace (junto al sql seed) si se quiere hacer con un seed personalizado y seguro 
            string? machineId = this._environmentContext.GetMachineIdentity();
            var tableData = new List<(string Nombre, string Sql)>
            {
                ("SeedRoles", ReadResourceScript("100_Roles_Seed.sql")),
                ("SeedUsers", ReadResourceScript("101_User_Seed.sql")),
                ("SeedUserLogin", ReadResourceScript("103_UserLogin_Seed.sql")
                .Replace("{{CURRENT_MACHINE}}", machineId, StringComparison.Ordinal))
            };

            Populate(tableData, connection, transaction);

            transaction.Commit();

            // Activar WAL de forma persistente (Modo monopuesto)
            using (var walCmd = new SqliteCommand("PRAGMA journal_mode = WAL; PRAGMA synchronous = NORMAL;", connection))
            {
                walCmd.ExecuteNonQuery();
            }

            this._statusNotifier.NotifyStatus("SQLite", "Estructura y semillas instaladas con éxito.", "OK");
            return true;

        }
        catch (Exception ex)
        {
            this._statusNotifier.NotifyStatus("SQLite", ex.Message, "ERROR");
            throw;
        }
    }

    private static string ReadResourceScript(string resource)
    {
        var assembly = typeof(SqLiteDbInstaller).Assembly;

        string? fullResource = Array.Find(assembly.GetManifestResourceNames(),
            name => name.EndsWith(resource, StringComparison.OrdinalIgnoreCase));

        if (fullResource == null)
            throw new FileNotFoundException($"No se pudo encontrar el recurso embebido del script SQL: '{resource}'.");

        using var stream = assembly.GetManifestResourceStream(fullResource);
        if (stream == null) throw new InvalidOperationException($"No se pudo abrir el flujo del recurso: {fullResource}");

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static void Populate(List<(string, string)> data, SqliteConnection connection, SqliteTransaction transaction)
    {
        if (data.Count > 0)
        {
            foreach ((string, string) dat in data)
            {
                var command = new SqliteCommand(dat.Item2, connection, transaction);
                command.ExecuteNonQuery();
            }
        }
    }
}