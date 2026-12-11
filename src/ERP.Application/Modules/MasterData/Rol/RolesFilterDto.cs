using System;

namespace ERP.Application.Modules.MasterData.Rol;

public sealed record class RolesFilterDto
{
    public long Id { get; init; }
    public string Name { get; init; }
    public string Description { get; init; }

    /// <summary>
    /// Inicializa una nueva instancia <see cref="RolesFilterDto"/>.
    /// </summary>
    /// <param name="id">Roles.Id (PK)</param>
    /// <param name="name">Roles.Name</param>
    /// <param name="description">Roles.Description</param>
    public RolesFilterDto(long id, string name, string description)
    {
        this.Id = id;
        this.Name = name;
        this.Description = description;
    }
}
