using System;

namespace ERP.Application.Modules.MasterData.Rol;

public sealed record class RolesDto
{
    public long Id { get; init; }
    public string Name { get; init; }
    public string Description { get; init; }
    public bool NasCanRead { get; init; }
    public bool NasCanWrite { get; init; }

    /// <summary>
    /// Inicializa una nueva instancia <see cref="RolesDto"/>.
    /// </summary>
    /// <param name="id">Roles.Id (PK)</param>
    /// <param name="name">Roles.Name</param>
    /// <param name="description">Roles.Description</param>
    /// <param name="nasCanRead">Roles.NasCanRead</param>
    /// <param name="nasCanWrite">Roles.NasCanWrite</param>
    public RolesDto(long id, string name, string description, bool nasCanRead, bool nasCanWrite)
    {
        this.Id = id;
        this.Name = name;
        this.Description = description;
        this.NasCanRead = nasCanRead;
        this.NasCanWrite = nasCanWrite;
    }
}
