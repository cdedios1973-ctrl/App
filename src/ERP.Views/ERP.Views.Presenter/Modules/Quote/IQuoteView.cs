using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using ERP.Application.Modules.Quote;

namespace ERP.Views.Presenter.Modules.Quote;

public interface IQuoteView
{
    long QuoteId { get; set; }

    QuoteDto? SelectedQuote { get; }

    event EventHandler? SelectClick;
    event EventHandler? ViewLoaded;
    event EventHandler? ViewClosed;

    void SetQuote(List<QuoteDto>? quotes);
    void DisplayErrors(List<string> errors);
}
