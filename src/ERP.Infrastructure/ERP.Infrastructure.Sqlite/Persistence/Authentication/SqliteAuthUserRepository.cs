using System;
using ERP.Application.Authentication.Dto;
using ERP.Application.Authentication.Repository;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Interfaces.Authentication;
using Microsoft.Data.Sqlite;

namespace ERP.Infrastructure.Sqlite;

internal class SqliteAuthUserRepository : IAuthUserReadRepository
{
    private readonly IConnectionStringService _connectionStringService;
    private readonly IEnvironmentContext _environmentContext;

    public SqliteAuthUserRepository(IConnectionStringService connectionStringService, IEnvironmentContext environmentContext)
    {
        this._connectionStringService = connectionStringService ?? throw new ArgumentNullException(nameof(connectionStringService));
        this._environmentContext = environmentContext ?? throw new ArgumentNullException(nameof(environmentContext));
    }

    public AuthUserDto? Find(UserLoginQueryDto userToLogin)
    {

        if (string.IsNullOrWhiteSpace(_environmentContext.GetMachineIdentity()) || string.IsNullOrWhiteSpace(_environmentContext.GetCurrentUserIdentity()))
            throw new UnauthorizedAccessException("Identidad de máquina o usuario no válida para realizar la consulta.");

        if (userToLogin == null)
            throw new ArgumentNullException(nameof(userToLogin));

        if ( string.IsNullOrWhiteSpace(userToLogin.UserName))
            throw new ArgumentNullException(nameof(userToLogin));

        const string SQL_SELECT = "SELECT [User].[Id], [User].[Name], [User].[Fk_Role], [UserLogin].[MachineName], [UserLogin].[Password] " +
        "FROM UserLogin INNER JOIN User ON [UserLogin].[UserId] = [User].[Id] " +
        "WHERE [User].[IsActive] = 1 " +
        "AND [UserLogin].[UserName] = @UserName;";

        AuthUserDto? loggedUser = null;

        using var connection = new SqliteConnection(this._connectionStringService.GetConnectionString());
        using var cmd = new SqliteCommand(SQL_SELECT, connection);

        cmd.Parameters.Add("@UserName", SqliteType.Text).Value = userToLogin.UserName;

        connection.Open();

        using SqliteDataReader reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            int idIndex = reader.GetOrdinal("Id");
            int nameIndex = reader.GetOrdinal("Name");
            int passIndex = reader.GetOrdinal("Password");
            int roleIndex = reader.GetOrdinal("Fk_Role");
            int machineIndex = reader.GetOrdinal("MachineName");

            loggedUser = new AuthUserDto(
                userId: reader.GetInt64(idIndex),
                userName: reader.GetString(nameIndex),
                passwordHash: reader.GetString(passIndex),
                fk_role : reader.GetString(roleIndex),
                machineName: reader.GetString(machineIndex));

            if (reader.Read())
                throw new InvalidOperationException("¡Alerta crítica! Se detectaron múltiples usuarios con las mismas credenciales.");
        }

        return loggedUser;
    }
}