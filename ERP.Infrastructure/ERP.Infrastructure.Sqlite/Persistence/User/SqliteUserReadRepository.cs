using System;
using System.Collections.Generic;
using ERP.Application.Common.Interfaces;
using ERP.Application.Modules.Users;
using ERP.Application.Modules.Users.Repository;
using ERP.Domain.Interfaces.Authentication;
using Microsoft.Data.Sqlite;

namespace ERP.Infrastructure.Sqlite;

internal sealed class SqliteUserReadRepository : IUserReadRepository
{
    private readonly IConnectionStringService _connectionStringService;
    private readonly ISessionContext _sessionContext;

    // Seleccionamos columnas explícitas en lugar de SELECT * para evitar romper el mapeo si añades columnas luego
    private const string BaseSelectSql = """
        SELECT Id, Name, Surname, Address, CountryIdentity, Role, Active 
        FROM User
        """;

    public SqliteUserReadRepository(IConnectionStringService connectionStringService, ISessionContext sessionContext)
    {
        ArgumentNullException.ThrowIfNull(connectionStringService);
        ArgumentNullException.ThrowIfNull(sessionContext);

        _connectionStringService = connectionStringService;
        _sessionContext = sessionContext;
    }

    public List<UserDto> GetByActiveStatus(bool isActive = true)
    {
        EnsureAuthenticated();

        const string sql = $"{BaseSelectSql} WHERE Active = @Active;";

        using var connection = new SqliteConnection(_connectionStringService.GetConnectionString());
        using var cmd = new SqliteCommand(sql, connection);
        cmd.Parameters.Add("@Active", SqliteType.Integer).Value = isActive ? 1 : 0;

        connection.Open();
        using var reader = cmd.ExecuteReader();

        return MapUsers(reader);
    }

    public List<UserDto> FindByName(string name, bool onlyActive = true)
    {
        EnsureAuthenticated();
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        const string sql = $"{BaseSelectSql} WHERE Active = @Active AND Name LIKE @Name;";

        using var connection = new SqliteConnection(_connectionStringService.GetConnectionString());
        using var cmd = new SqliteCommand(sql, connection);
        cmd.Parameters.Add("@Active", SqliteType.Integer).Value = onlyActive ? 1 : 0;
        cmd.Parameters.Add("@Name", SqliteType.Text).Value = $"%{name.Trim()}%";

        connection.Open();
        using var reader = cmd.ExecuteReader();

        return MapUsers(reader);
    }

    private void EnsureAuthenticated()
    {
        if (!_sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("Identidad de máquina o usuario no válida para realizar la consulta.");
    }

    private static List<UserDto> MapUsers(SqliteDataReader reader)
    {
        List<UserDto> users = [];

        int idIndex = reader.GetOrdinal("Id");
        int nameIndex = reader.GetOrdinal("Name");
        int surnameIndex = reader.GetOrdinal("Surname");
        int addressIndex = reader.GetOrdinal("Address");
        int countryIdIndex = reader.GetOrdinal("CountryIdentity");
        int roleIdIndex = reader.GetOrdinal("Role");
        int activeIndex = reader.GetOrdinal("Active");

        while (reader.Read())
        {
            users.Add(new UserDto(
                id: reader.GetInt64(idIndex),
                name: reader.GetString(nameIndex),
                surname: reader.GetString(surnameIndex),
                address: reader.GetString(addressIndex),
                countryIdentity: reader.GetString(countryIdIndex),
                role: reader.GetString(roleIdIndex),
                active: reader.GetInt32(activeIndex)));
        }

        return users;
    }
}
