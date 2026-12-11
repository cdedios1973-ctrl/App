using System;
using Microsoft.Data.Sqlite;
using ERP.Domain.Entity;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Interfaces.Authentication;
using ERP.Application.Modules.MasterData.Users.Repository;

namespace ERP.Infrastructure.Sqlite;

/// <summary>
/// Proporciona la implementación de comandos SQL de escritura para la entidad <see cref="User"/> en SQLite.
/// </summary>
internal sealed class SqliteUserWriteRepository : IUserWriteRepository
{
    private readonly IConnectionStringService _connectionStringService;
    private readonly ISessionContext _sessionContext;

    public SqliteUserWriteRepository(IConnectionStringService connectionStringService, ISessionContext sessionContext)
    {
        this._connectionStringService = connectionStringService ?? throw new ArgumentNullException(nameof(connectionStringService));
        this._sessionContext = sessionContext ?? throw new ArgumentNullException(nameof(sessionContext));
    }

    /// <summary>
    /// Inserta el registro del usuario actual en la base de datos.
    /// </summary>
    /// <param name="user">La entidad User a insertar en la base de datos.</param>
    /// <returns>Devuelve <see langword="true"/> si la inserción y transacción tuvieron éxito; de lo contrario, <see langword="false"/>.</returns>
    public bool Insert(User user)
    {
        this._sessionContext.EnsureAuthenticated();
        EnsureData(user);

        const string sqlInsert = """
            INSERT INTO User (Name, Surname, Address, CountryIdentity, Fk_Role, IsActive) 
            VALUES (@Name, @Surname, @Address, @CountryIdentity, @Fk_Role, @IsActive); 
            SELECT last_insert_rowid();
            """;
        using var connection = new SqliteConnection(_connectionStringService.GetConnectionString());
        connection.Open();

        using var transaction = connection.BeginTransaction();
        using var command = new SqliteCommand(sqlInsert, connection, transaction);

        command.Parameters.Add("@Name", SqliteType.Text).Value = user.Name;
        command.Parameters.Add("@Surname", SqliteType.Text).Value = user.Surname;
        command.Parameters.Add("@Address", SqliteType.Text).Value = user.Address;
        command.Parameters.Add("@CountryIdentity", SqliteType.Text).Value = user.CountryIdentity;
        command.Parameters.Add("@Fk_Role", SqliteType.Integer).Value = user.Fk_Role;
        command.Parameters.Add("@IsActive", SqliteType.Integer).Value = user.IsActive ? 1 :0;

        long lid = Convert.ToInt64(command.ExecuteScalar());

        if (lid <= 0)
            return false;

        // Aquí puede ir el bucle foreach con los detalles si procediera
        transaction.Commit();
        return true;
    }

    /// <summary>
    /// Modifica el registro del usuario actual en la base de datos.
    /// </summary>
    public bool Update(User user)
    {
        this._sessionContext.EnsureAuthenticated();
        EnsureData(user);

        const string sqlUpdate = """
            UPDATE User 
            SET Name = @Name, Surname = @Surname, Address = @Address, 
            Fk_Role = @Fk_Role,
            IsActive = @IsActive
            WHERE ID = @Id;
            """;
        using var connection = new SqliteConnection(_connectionStringService.GetConnectionString());
        connection.Open();

        using var transaction = connection.BeginTransaction();
        using var command = new SqliteCommand(sqlUpdate, connection, transaction);

        command.Parameters.Add("@Id", SqliteType.Integer).Value = user.Id;
        command.Parameters.Add("@Name", SqliteType.Text).Value = user.Name;
        command.Parameters.Add("@Surname", SqliteType.Text).Value = user.Surname;
        command.Parameters.Add("@Address", SqliteType.Text).Value = user.Address;
        command.Parameters.Add("@Fk_Role", SqliteType.Integer).Value = user.Fk_Role;
        command.Parameters.Add("@IsActive", SqliteType.Integer).Value = user.IsActive ? 1 : 0;

        bool isSuccess = command.ExecuteNonQuery() > 0;

        if (isSuccess)
            transaction.Commit();

        return isSuccess;
    }

    /// <summary>
    /// Elimina lógicamente el registro del usuario actual en la base de datos.
    /// </summary>
    public bool Delete(User user)
    {
        this._sessionContext.EnsureAuthenticated();
        EnsureData(user);

        const string sqlDelete = "UPDATE User SET IsActive = 0 WHERE ID = @Id;";
        using var connection = new SqliteConnection(_connectionStringService.GetConnectionString());
        connection.Open();

        using var transaction = connection.BeginTransaction();
        using var command = new SqliteCommand(sqlDelete, connection, transaction);

        command.Parameters.Add("@Id", SqliteType.Integer).Value = user.Id;

        bool isSuccess = command.ExecuteNonQuery() > 0;

        if (isSuccess)
            transaction.Commit();

        return isSuccess;
    }

    private static void EnsureData(User user)
    {
        if (user == null)
            throw new ArgumentNullException(nameof(user));
    }
}
