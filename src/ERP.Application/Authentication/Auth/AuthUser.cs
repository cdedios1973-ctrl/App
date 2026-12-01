using System;

/// <summary>
/// Sesión de Usuario; uso interno de la aplicación; Auditoría de registros.
/// </summary>

namespace ERP.Application.Authentication;

public sealed record class AuthUser
{
    internal long UserId { get; init; }
    internal string UserName { get; init; }
    internal string MachineName { get; init; }
    internal string Role { get; init; }

    /// <summary>
    /// Inicializa una nueva instancia <see cref="AuthUser"/>.
    /// </summary>
    /// <param name="userId">Id de usuario</param>
    /// <param name="userName">Nombre de usuario</param>
    /// <param name="machineName">Identidad del pc</param>
    /// <param name="role">Rol del usuario</param>
    public AuthUser(long userId, string userName, string machineName, string role)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(userId);
        ArgumentException.ThrowIfNullOrWhiteSpace(userName);
        ArgumentException.ThrowIfNullOrWhiteSpace(machineName);
        ArgumentException.ThrowIfNullOrWhiteSpace(role);

        UserId = userId;
        UserName = userName;
        MachineName = machineName;
        Role = role.ToUpperInvariant();

    }
}
