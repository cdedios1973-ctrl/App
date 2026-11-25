using System;

/// <summary>
/// POCO de la tabla maestra 'Roles' (Logic - Persistence).
/// </summary>
namespace ERP.Domain.Entity;

public sealed record class Roles
{
    public long Id { get; init; }
    public string Name { get; init; }
    public string Description { get; init; }

    /// <summary>
    /// Inicializa una nueva instancia <see cref="Roles"/>.
    /// </summary>
    /// <param name="id">Roles.Id (PK)</param>
    /// <param name="name">Roles.Name</param>
    /// <param name="description">Roles.Description</param>
    public Roles(long id, string name, string description) 
    {
        this.Id = id;
        this.Name = name;
        this.Description = description;
    }
}