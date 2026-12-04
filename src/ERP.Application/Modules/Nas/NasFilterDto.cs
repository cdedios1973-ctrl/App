using System;

/// <summary>
/// FilterDto 'Nas'.
/// </summary>

namespace ERP.Application.Modules.Nas;

// TODO : Pendiente de revisar bien los filtros. Y permisos del usuario a que puede acceder, tiene que estar bien definido en el NAS.
public sealed record class NasFilterDto
{
    public string? Id { get; init; } = string.Empty;
    public string? DocumentType { get; init; } = string.Empty;
    public string EntityIdentity { get; init; }
    public string EntityType { get; init; }

    /// <summary>
    /// Inicializa una nueva instancia de la clase <see cref="NasFilterDto"/>.
    /// </summary>
    /// <param name="entityIdentity">Ientificador de Entidad</param>
    /// <param name="entityType">Tipo de Entidad</param>
    /// <param name="id">ID de documento</param>
    /// <param name="documentType">Tipo de documento</param>
    public NasFilterDto(string entityIdentity, string entityType, string ? id = null, string? documentType = null) 
    {
        this.Id = id;
        this.DocumentType = documentType;
        this.EntityIdentity = entityIdentity;
        this.EntityType = entityType;
    }
}