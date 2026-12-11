using System;

namespace ERP.Application.Modules.Quote;

public sealed record class QuoteDto
{
    public long Id { get; init; }
    public string QuoteId { get; init; }
    public bool IsDeleted { get; init; }
    public long FkCustomer { get; init; }
    public string CustomerName { get; init; }
    public string QuoteDate { get; init; }

    /// <summary>
    /// Inicializa una nueva instancia <see cref="QuoteDto"/>.
    /// </summary>
    /// <param name="id">Quote.Id (PK)</param>
    /// <param name="quoteId">Quote.QuoteId (PK)</param>
    /// <param name="isDeleted">Quote.IsDeleted</param>
    /// <param name="fkCustomer">Quote.Fk_Customer (FK - Customer)</param>
    /// <param name="customerName">Quote.AsCustomer (Left Join Quote.fk_Customer on Customer.Pk)</param>
    /// <param name="quoteDate">Quote.QuoteDate</param>
    public QuoteDto(long id, string quoteId, bool isDeleted, long fkCustomer, string customerName, string quoteDate)
    {
        this.Id = id;
        this.QuoteId = quoteId;
        this.IsDeleted = isDeleted;
        this.FkCustomer = fkCustomer;
        this.CustomerName = customerName;
        this.QuoteDate = quoteDate;
    }

}
