using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using ERP.Application.Common.Interfaces;
using ERP.Application.Modules.Rol.Repository;
using ERP.Domain.Entity;
using ERP.Domain.Interfaces.Authentication;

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
        EnsureAuthenticated();
        EnsureData(role);

        const string sqlInsert = """
            INSERT INTO [Roles] (Name, Description) 
            VALUES (@Name, @Description); 
            """;

        using var connection = new SqliteConnection(_connectionStringService.GetConnectionString());
        connection.Open();

        using var transaction = connection.BeginTransaction();
        using var command = new SqliteCommand(sqlInsert, connection, transaction);

        command.Parameters.Add("@Name", SqliteType.Text).Value = role.Name;
        command.Parameters.Add("@Description", SqliteType.Text).Value = role.Description;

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
        EnsureAuthenticated();
        EnsureData(role);

        const string sqlUpdate = """
            UPDATE [Roles] 
            SET Name = @Name, Description = @Description
            WHERE ID = @Id;
            """;

        using var connection = new SqliteConnection(_connectionStringService.GetConnectionString());
        connection.Open();

        using var transaction = connection.BeginTransaction();
        using var command = new SqliteCommand(sqlUpdate, connection, transaction);

        command.Parameters.Add("@Id", SqliteType.Integer).Value = role.Id;
        command.Parameters.Add("@Name", SqliteType.Text).Value = role.Name;
        command.Parameters.Add("@Description", SqliteType.Text).Value = role.Description;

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
        EnsureAuthenticated();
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

    private void EnsureAuthenticated()
    {
        if (!this._sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("Identidad de máquina o usuario no válida para realizar la consulta.");
    }

    private static void EnsureData(Roles role) 
    {
        if (role == null)
            throw new ArgumentNullException(nameof(role));
    }
}
