using System;

using ERP.Application.Common.Interfaces;
using ERP.Application.Modules.Users;
using ERP.Application.Modules.Users.Repository;
using ERP.Domain.Interfaces.Authentication;
using ERP.Domain.Queries;
using Microsoft.Data.Sqlite;

namespace ERP.Infrastructure.Sqlite;

internal class SqliteUserReadRepository : IUserReadRepository
{
    private readonly IConnectionStringService _connectionStringService;
    private readonly ISessionContext _sessionContext;

    public SqliteUserReadRepository(IConnectionStringService connectionStringService, ISessionContext sessionContext)
    {
        ArgumentNullException.ThrowIfNull(connectionStringService);
        this._connectionStringService = connectionStringService;
        this._sessionContext = sessionContext;
    }

    public List<UserDto>? Find(UserDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (!this._sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("Identidad de máquina o usuario no válida para realizar la consulta.");

        const string SQL_SELECT = "SELECT * FROM User WHERE [User].[Active] = @Active ";
        //"AND [User].[Name] = @UName;";

        var users = new List<UserDto>();

        using var connection = new SqliteConnection(this._connectionStringService.GetConnectionString());
        using var cmd = new SqliteCommand(SQL_SELECT, connection);

        cmd.Parameters.Add("@Active", SqliteType.Integer).Value = dto.Active;

        connection.Open();

        using SqliteDataReader reader = cmd.ExecuteReader();

        int idIndex = reader.GetOrdinal("Id");
        int nameIndex = reader.GetOrdinal("Name");
        int surnameIndex = reader.GetOrdinal("Surname");
        int addressIndex = reader.GetOrdinal("Address");
        int countryIdIndex = reader.GetOrdinal("CountryIdentity");
        int activeIndex = reader.GetOrdinal("active");

        while (reader.Read())
        {
            users.Add(new UserDto(
                id: reader.GetInt64(idIndex),
                name: reader.GetString(nameIndex),
                surname: reader.GetString(surnameIndex),
                address: reader.GetString(addressIndex),
                countryIdentity: reader.GetString(countryIdIndex),
                active: reader.GetInt32(activeIndex)));
        }

        return users;
    }
}