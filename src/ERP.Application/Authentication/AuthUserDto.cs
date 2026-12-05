using System;

namespace ERP.Application.Authentication.Dto;

/// <summary>
/// DTO para inicio de sesión de usuario.
/// <remarks>Esta clase NO es serializable.</remarks> 
/// </summary>
public sealed record class AuthUserDto
{
    public long UserId { get; init; }
    public string UserName { get; init; }
    public string PasswordHash { get; init; }
    public string MachineName { get; init; }
    public string Fk_Role { get; init; }

    /// <summary>
    /// Inicializa una nueva instancia <see cref="AuthUserDto"/>.
    /// </summary>
    /// <param name="userId">Id de usuario</param>
    /// <param name="userName">Nombre de usuario</param>
    /// <param name="passwordHash">Password de usuario</param>
    /// <param name="machineName">Identidad del pc</param>
    /// <param name="fk_role">Rol del usuario</param>
    public AuthUserDto(long userId, string userName, string passwordHash, string machineName, string fk_role)
    {
        if (userId is <= 0)
            throw new ArgumentOutOfRangeException(nameof(userId), "El ID de usuario debe ser mayor que cero.");

        if (string.IsNullOrWhiteSpace(userName))
            throw new ArgumentException("El nombre de usuario no puede estar vacío.", nameof(userName));

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("El password no puede estar vacío.", nameof(passwordHash));

        if (string.IsNullOrWhiteSpace(machineName))
            throw new ArgumentException("El identificador del equipo (MachineName) es obligatorio para iniciar sesión.", nameof(machineName));

        UserId = userId;
        UserName = userName;
        PasswordHash = passwordHash;
        MachineName = machineName;
        Fk_Role = fk_role;
    }
}