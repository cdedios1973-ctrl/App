using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ERP.Views.Presenter.Modules.Quote;

public sealed class QuotePresenter
{
    private readonly IQuoteView _view;

    public QuotePresenter(IQuoteView view)
    { 
        this._view = view ?? throw new ArgumentNullException(nameof(view));
    }

}
