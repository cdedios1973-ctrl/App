using System;

namespace ERP.Domain.Entity;

/// <summary>
/// Representa el objeto de entidad de datos (POCO) de la tabla maestra 'Tax'.
/// </summary>
public sealed record class Tax
{
    /// <summary>Identificador único de base de datos (PK).</summary>
    public long Id { get; init; }
    /// <summary>El impuesto esta en vigor si / no.</summary>
    public bool IsActive { get; init; }
    /// <summary>Nombre del Impuesto.</summary>
    public string Name { get; init; } = string.Empty;
    /// <summary>Año de entrada en vigor del Impuesto.</summary>
    public string Year { get; init; } = string.Empty;
    /// <summary>Observaciones del Impuesto.</summary>
    public string Observation { get; init; } = string.Empty;
    /// <summary>Valor del Impuesto (ej: 16 == 16% o 5,21).</summary>
    public decimal Value { get; init; } = 0;
    /// <summary>Fecha Inicio vigor del Impuesto.</summary>
    public DateTime ApplyDate { get; init; }

}