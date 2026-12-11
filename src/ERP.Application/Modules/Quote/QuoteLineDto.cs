using System;

namespace ERP.Application.Modules.Quote;

/// <summary>
/// Representa el objeto de transferencia de datos (DTO) para una línea de presupuesto.
/// </summary>
public sealed record class QuoteLineDto
{
    /// <summary>Identificador único de base de datos (PK).</summary>
    public long Id { get; init; }

    /// <summary>Clave foránea de la cabecera del presupuesto (<c>Quote.Id</c>).</summary>
    public long QuoteFk { get; init; }

    /// <summary>Clave foránea del artículo (<c>Product.Id</c>).</summary>
    public long ItemFk { get; init; }

    /// <summary>Nombre del artículo en el momento de emitir el presupuesto (desnormalizado para UI/Ticket).</summary>
    public string ItemName { get; init; } = string.Empty;

    /// <summary>Clave foránea del impuesto aplicable (<c>Tax.Id</c>).</summary>
    public long TaxFk { get; init; }

    /// <summary>Porcentaje de impuesto aplicado (ej. 21.00).</summary>
    public decimal TaxRate { get; init; }

    /// <summary>Cantidad del artículo en unidades reales.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Precio unitario del artículo.</summary>
    public decimal UnitPrice { get; init; }

    /// <summary>Importe de descuento directo en euros aplicado a la línea.</summary>
    public decimal DirectDiscountAmount { get; init; }

    /// <summary>Porcentaje de descuento directo aplicado a la línea.</summary>
    public decimal DirectDiscountPercentage { get; init; }

    /// <summary>Base imponible neta de la línea (tras aplicar descuentos).</summary>
    public decimal Subtotal { get; init; }

    /// <summary>Importe total final de la línea (con impuestos incluidos).</summary>
    public decimal Total { get; init; }

    /// <summary>Información de auditoría de la última modificación.</summary>
    public string LastModifiedBy { get; init; } = string.Empty;

}