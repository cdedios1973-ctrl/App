using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Interfaces.Authentication;
using ERP.Application.Modules.MasterData.Rol;
using ERP.Application.Modules.MasterData.Rol.Repository;

namespace ERP.Infrastructure.Sqlite;

internal sealed class SqliteRolesReadRepository : IRolesReadRepository
{
    private readonly ISessionContext _sessionContext;
    private readonly IConnectionStringService _connectionStringService;

    public SqliteRolesReadRepository(ISessionContext sessionContext, IConnectionStringService connectionStringService)
    {
        this._sessionContext = sessionContext ?? throw new ArgumentNullException(nameof(sessionContext));
        this._connectionStringService = connectionStringService ?? throw new ArgumentNullException(nameof(connectionStringService));
    }

    public bool SearchByName(RolesFilterDto filter)
    {
        this._sessionContext.EnsureAuthenticated();

        if (string.IsNullOrWhiteSpace(filter.Name))
            throw new ArgumentNullException(nameof(filter.Name));

        const string sql = """
                SELECT COUNT(1) 
                FROM Roles 
                WHERE UPPER(TRIM(Name)) = UPPER(TRIM(@Name));
                """;

        using var connection = new SqliteConnection(_connectionStringService.GetConnectionString());
        using var cmd = new SqliteCommand();
        
        cmd.Connection = connection;
        cmd.Parameters.Add("@Name", SqliteType.Text).Value = $"%{filter.Name.Trim()}%";

        cmd.CommandText = sql;
        connection.Open();

        var count = Convert.ToInt64(cmd.ExecuteScalar());
        return count > 0;

    }

    public List<RolesDto> Search(RolesFilterDto filter)
    {
        this._sessionContext.EnsureAuthenticated();

        const string BASE_SQL = """
            SELECT [Id], [Name], [Description], [NasCanRead], [NasCanWrite] 
            FROM Roles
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

        cmd.CommandText = sql.ToString();
        connection.Open();

        using var reader = cmd.ExecuteReader();

        return MapUsers(reader);
    }

    private static List<RolesDto> MapUsers(SqliteDataReader reader)
    {
        List<RolesDto> roles = [];

        int idIndex = reader.GetOrdinal("Id");
        int nameIndex = reader.GetOrdinal("Name");
        int descriptionIndex = reader.GetOrdinal("Description");
        int NasCanReadIndex = reader.GetOrdinal("NasCanRead");
        int NasCanWriteIndex = reader.GetOrdinal("NasCanWrite");

        while (reader.Read())
        {
            roles.Add(new RolesDto(
                id: reader.GetInt64(idIndex),
                name: reader.GetString(nameIndex),
                description: reader.GetString(descriptionIndex),
                nasCanRead: reader.GetInt64(NasCanReadIndex) == 1,
                nasCanWrite: reader.GetInt64(NasCanWriteIndex) == 1 ));
        }

        return roles;
    }
}