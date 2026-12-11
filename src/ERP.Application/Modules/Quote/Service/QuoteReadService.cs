using System;
using System.Collections.Generic;
using ERP.Application.Modules.Quote;
using ERP.Application.Modules.Quote.Repository;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Modules.Quote.Service;

public sealed class QuoteReadService : IQuoteReadService
{
    private readonly ISessionContext _sessionContext;
    private readonly IQuoteReadRepository _quoteReadRepository;

    public QuoteReadService(ISessionContext sessionContext, IQuoteReadRepository quoteReadRepository)
    {
        this._sessionContext = sessionContext ?? throw new ArgumentNullException(nameof(sessionContext));
        this._quoteReadRepository = quoteReadRepository ?? throw new ArgumentNullException(nameof(quoteReadRepository));
    }

    public List<QuoteDto> SearchQuote(QuoteFilterDto filter)
    {
        if (!this._sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("El usuario no tiene permisos para acceder a este área, contacte con el Administrador del sistema.");

        return this._quoteReadRepository.Search(filter);
    }
}

