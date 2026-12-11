using System;

namespace ERP.Domain.Entity;

/// <summary>
/// Representa el objeto de entidad de datos (POCO) de la tabla maestra 'Product'.
/// </summary>
public sealed record class Product
{
    /// <summary>Identificador único de base de datos (PK).</summary>
    public long Id { get; init; }
    /// <summary>El articulo esta en vigor si / no.</summary>
    public bool IsActive { get; init; }
    /// <summary>Id de la tabla Tax.</summary>
    public long TaxId { get; init; }
    /// <summary>Nombre del Articulo.</summary>
    public string Name { get; init; } = string.Empty;
    /// <summary>Observaciones del Producto.</summary>
    public string Observation { get; init; } = string.Empty;
    /// <summary>Precio del articulo.</summary>
    public decimal Price { get; init; } = 0;
    /// <summary>Auditoria: Ultima modificacion realizada.</summary>
    public string LastModifiedBy { get; init; } = string.Empty;
}