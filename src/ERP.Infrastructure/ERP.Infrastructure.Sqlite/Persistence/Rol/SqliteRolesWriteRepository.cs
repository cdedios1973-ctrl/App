using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Entity;
using ERP.Domain.Interfaces.Authentication;
using ERP.Application.Modules.MasterData.Rol.Repository;

namespace ERP.Infrastructure.Sqlite;

/// <summary>
/// Proporciona la implementación de comandos SQL de escritura para la entidad <see cref="Roles"/> en SQLite.
/// </summary>
internal sealed class SqliteRolesWriteRepository : IRolesWriteRepository
{
    private readonly ISessionContext _sessionContext;
    private readonly IConnectionStringService _connectionStringService;

    public SqliteRolesWriteRepository(ISessionContext sessionContext, IConnectionStringService connectionStringService)
    {
        this._sessionContext = sessionContext ?? throw new ArgumentNullException(nameof(sessionContext));
        this._connectionStringService = connectionStringService ?? throw new ArgumentNullException(nameof(connectionStringService));
    }

    /// <summary>
    /// Inserta el registro de rol actual en la base de datos.
    /// </summary>
    /// <param name="role">La entidad Rol a insertar en la base de datos.</param>
    /// <returns>Devuelve <see langword="true"/> si la inserción y transacción tuvieron éxito; de lo contrario, <see langword="false"/>.</returns>
    public bool Insert(Roles role)
    {
        this._sessionContext.EnsureAuthenticated();
        EnsureData(role);

        const string sqlInsert = """
            INSERT INTO [Roles] (Name, Description, NasCanRead, NasCanWrite) 
            VALUES (@Name, @Description, @NasCanRead, @NasCanWrite); 
            """;

        using var connection = new SqliteConnection(_connectionStringService.GetConnectionString());
        connection.Open();

        using var transaction = connection.BeginTransaction();
        using var command = new SqliteCommand(sqlInsert, connection, transaction);

        command.Parameters.Add("@Name", SqliteType.Text).Value = role.Name;
        command.Parameters.Add("@Description", SqliteType.Text).Value = role.Description;
        command.Parameters.Add("@NasCanRead", SqliteType.Integer).Value = role.NasCanRead ? 1 : 0;
        command.Parameters.Add("@NasCanWrite", SqliteType.Integer).Value = role.NasCanWrite ? 1 : 0;

        long lid = Convert.ToInt64(command.ExecuteScalar());

        if (lid <= 0)
            return false;

        transaction.Commit();
        return true;
    }

    /// <summary>
    /// Modifica el registro del rol actual en la base de datos.
    /// </summary>
    public bool Update(Roles role)
    {
        this._sessionContext.EnsureAuthenticated();
        EnsureData(role);

        const string sqlUpdate = """
            UPDATE [Roles] 
            SET [Name] = @Name, [Description] = @Description,
            [NasCanRead] = @NasCanRead, [NasCanWrite] = @NasCanWrite
            WHERE ID = @Id;
            """;

        using var connection = new SqliteConnection(_connectionStringService.GetConnectionString());
        connection.Open();

        using var transaction = connection.BeginTransaction();
        using var command = new SqliteCommand(sqlUpdate, connection, transaction);

        command.Parameters.Add("@Id", SqliteType.Integer).Value = role.Id;
        command.Parameters.Add("@Name", SqliteType.Text).Value = role.Name;
        command.Parameters.Add("@Description", SqliteType.Text).Value = role.Description;
        command.Parameters.Add("@NasCanRead", SqliteType.Integer).Value = role.NasCanRead ? 1 : 0;
        command.Parameters.Add("@NasCanWrite", SqliteType.Integer).Value = role.NasCanWrite ? 1 : 0;

        bool isSuccess = command.ExecuteNonQuery() > 0;

        if (isSuccess)
            transaction.Commit();

        return isSuccess;
    }

    /// <summary>
    /// Elimina lógicamente el registro del rol actual en la base de datos.
    /// </summary>
    public bool Delete(Roles role)
    {
        this._sessionContext.EnsureAuthenticated();
        EnsureData(role);

        const string sqlDelete = "UPDATE [Roles] SET Active = 0 WHERE ID = @Id;";

        using var connection = new SqliteConnection(_connectionStringService.GetConnectionString());
        connection.Open();

        using var transaction = connection.BeginTransaction();
        using var command = new SqliteCommand(sqlDelete, connection, transaction);

        command.Parameters.Add("@Id", SqliteType.Integer).Value = role.Id;

        bool isSuccess = command.ExecuteNonQuery() > 0;

        if (isSuccess)
            transaction.Commit();

        return isSuccess;
    }

    private static void EnsureData(Roles role) 
    {
        if (role == null)
            throw new ArgumentNullException(nameof(role));
    }
}
