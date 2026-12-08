using System;

namespace ERP.Application.Modules.Quote;

public sealed record class QuoteFilterDto
{
    public long Id { get; init; }
    public string QuoteId { get; init; }
    public bool IsDeleted { get; init; }
    public long FkCustomer { get; init; }
    public string QuoteDate { get; init; }

    /// <summary>
    /// Inicializa una nueva instancia <see cref="QuoteFilterDto"/>.
    /// </summary>
    /// <param name="id">Quote.Id (PK)</param>
    /// <param name="quoteId">Quote.QuoteId (PK)</param>
    /// <param name="isDeleted">Quote.IsDeleted</param>
    /// <param name="fkCustomer">Quote.Fk_Customer (FK - Customer)</param>
    /// <param name="quoteDate">Quote.QuoteDate</param>
    public QuoteFilterDto(long id, string quoteId, bool isDeleted, long fkCustomer, string quoteDate)
    {
        this.Id = id;
        this.QuoteId = quoteId;
        this.IsDeleted = isDeleted;
        this.FkCustomer = fkCustomer;
        this.QuoteDate = quoteDate;
    }
}
