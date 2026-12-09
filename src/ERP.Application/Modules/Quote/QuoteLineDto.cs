using System;

namespace ERP.Application.Modules.Quote;

public sealed record class QuoteLineDto
{
    public long Id { get; init; }
    public bool IsDeleted { get; init; } // TODO : Ahora mismo no lo tengo claro.. como es un presupuesto si no esta aceptado -> lo mismo ni soft-delete ni na, delete y listo.
    public string QuoteLineId { get; init; }
    public DateTime? QuoteLineDate { get; init; }
    public long QuoteLineItemFk { get; init; } // TODO : crear la tabla de articulos.
    public string QuoteLineItemFkName { get; init; }
    public int QuoteLineQuantity { get; init; }
    public long QuoteLineTaxFk { get; init; } // TODO : crear la tabla de impuestos.
    public int QuoteLineTax { get; init; }
    public double QuoteLineSubtotal { get; init; } = 0;
    public long QuoteLineSellerFk { get; init; } // TODO : Crear la tabla de vendedores.
    public string QuoteLineSellerFkName { get; init; }
    public long QuoteLineDiscountLineFk { get; init; } // TODO : Crear la tabla de Lineas de descuento.
    public double QuoteLineDiscountLineValue { get; init; } // TODO : Valor de la tabla de descuentos.
    public int QuoteLineDirectDiscount { get; init; } // Descuento % directo.
    public string QuoteLineLasModifiedBy { get; init; } // Auditoría 'sessionContext.id + sessionContext.name + date' (de momento para probar)

    /// <summary>
    /// Inicializa una nueva instancia <see cref="QuoteLineDto"/>.
    /// </summary>
    /// <param name="id">QuoteLine.Id (PK)</param>
    /// <param name="isDeleted">QuoteLine.IsDeleted</param>
    /// <param name="quoteLineId">QuoteLine.IdLine (PK)</param>
    /// <param name="quoteLineDate">QuoteLine.Date</param>
    /// <param name="quoteLineItemFk">QuoteLine.FkItem</param>
    /// <param name="quoteLineItemFkName">QuoteLine.ItemName</param>
    /// <param name="quoteLineQuantity">QuoteLine.Quantity</param>
    /// <param name="quoteLineTaxFk">QuoteLine.TaxFk</param>
    /// <param name="quoteLineTax">QuoteLine.Tax</param>
    /// <param name="quoteLineSellerFk">QuoteLine.FkSeller</param>
    /// <param name="quoteLineSellerFkName">QuoteLine.FkSellerName</param>
    /// <param name="quoteLineDiscountLineFk">QuoteLine.FkDiscount</param>
    /// <param name="quoteLineDiscountLineValue">QuoteLine.FkDiscountValue</param>
    /// <param name="quoteLineDirectDiscount">QuoteLine.DirectDiscount</param>
    /// <param name="quoteLineLasModifiedBy">QuoteLine.LasModifiedBy</param>
    public QuoteLineDto(long id, bool isDeleted, string quoteLineId, DateTime? quoteLineDate,
        long quoteLineItemFk, string quoteLineItemFkName, int quoteLineQuantity, 
        long quoteLineTaxFk, int quoteLineTax,
        long quoteLineSellerFk, string quoteLineSellerFkName,
        long quoteLineDiscountLineFk, int quoteLineDiscountLineValue,
        int quoteLineDirectDiscount,
        string quoteLineLasModifiedBy )
    {
        this.Id = id;
        this.IsDeleted = isDeleted;
        this.QuoteLineId = quoteLineId;
        this.QuoteLineDate = quoteLineDate;
        this.QuoteLineItemFk = quoteLineItemFk;
        this.QuoteLineItemFkName = quoteLineItemFkName;
        this.QuoteLineQuantity = quoteLineQuantity;
        this.QuoteLineTaxFk = quoteLineTaxFk;
        this.QuoteLineTax = quoteLineTax;
        this.QuoteLineSellerFk = quoteLineSellerFk;
        this.QuoteLineSellerFkName = quoteLineSellerFkName;
        this.QuoteLineDiscountLineFk = quoteLineDiscountLineFk;
        this.QuoteLineDiscountLineValue = quoteLineDiscountLineValue;
        this.QuoteLineDirectDiscount = quoteLineDirectDiscount;
        this.QuoteLineLasModifiedBy = quoteLineLasModifiedBy;
    }
}
