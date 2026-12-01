using System;
using System.Collections.Generic;
using System.Text;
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

    public SqliteUserReadRepository(IConnectionStringService connectionStringService, ISessionContext sessionContext)
    {
        this._sessionContext = sessionContext ?? throw new UnauthorizedAccessException(nameof(sessionContext));
        this._connectionStringService = connectionStringService ?? throw new ArgumentNullException(nameof(connectionStringService));
    }

    public bool SearchByCountryIdentity(UserFilterDto filter)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(filter.CountryIdentity);

        EnsureAuthenticated();

        const string sql = """
                SELECT COUNT(1) 
                FROM User 
                WHERE UPPER(TRIM(CountryIdentity)) = UPPER(TRIM(@CountryIdentity));
                """;

        using var connection = new SqliteConnection(_connectionStringService.GetConnectionString());
        using var cmd = new SqliteCommand();
        
        cmd.Connection = connection;
        cmd.Parameters.Add("@CountryIdentity", SqliteType.Text).Value = filter.CountryIdentity.Trim();

        cmd.CommandText = sql;
        connection.Open();

        var count = Convert.ToInt64(cmd.ExecuteScalar());
        return count > 0;

    }

    public List<UserDto> Search(UserFilterDto filter)
    {
        EnsureAuthenticated();

        const string BASE_SQL = """
            SELECT
            [Id], [Name], [Surname], [Address], [CountryIdentity], [Fk_Role], [IsActive]
            FROM [User]
            """;

        var sql = new StringBuilder(BASE_SQL);
        sql.Append(" WHERE 1=1 ");

        using var connection = new SqliteConnection(_connectionStringService.GetConnectionString());
        using var cmd = new SqliteCommand();
        cmd.Connection = connection;

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            sql.Append(" AND Name LIKE @Name");
            cmd.Parameters.Add("@Name", SqliteType.Text).Value = $"%{filter.Name.Trim()}%";
        }
        if (!string.IsNullOrWhiteSpace(filter.Surname))
        {
            sql.Append(" AND Surname LIKE @Surname");
            cmd.Parameters.Add("@Surname", SqliteType.Text).Value = $"%{filter.Surname.Trim()}%";
        }
        if (filter.IsActive != null)
        {
            sql.Append(" AND IsActive LIKE @IsActive");
            cmd.Parameters.Add("@IsActive", SqliteType.Integer).Value = filter.IsActive.Value ? 1 : 0;
        }

        cmd.CommandText = sql.ToString();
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
        int roleIdIndex = reader.GetOrdinal("Fk_Role");
        int activeIndex = reader.GetOrdinal("IsActive");

        while (reader.Read())
        {
            users.Add(new UserDto(
                id: reader.GetInt64(idIndex),
                name: reader.GetString(nameIndex),
                surname: reader.GetString(surnameIndex),
                address: reader.GetString(addressIndex),
                countryIdentity: reader.GetString(countryIdIndex),
                fk_role: reader.GetInt64(roleIdIndex),
                isActive: reader.GetInt32(activeIndex) == 1));
        }

        return users;
    }
}
