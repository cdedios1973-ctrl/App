using System;
using System.Collections.Generic;

using ERP.Application.Modules.Nas;

namespace ERP.Views.Presenter.Modules.Nas;

public interface INasModuleView
{
    // Filtros
    //string NasIdentityFilter { get; }
    //string NasTypeFilter { get; }

    //NasDocumentDto? NasSelectedItem { get; }

    void SetNasDocuments(List<NasDocumentDto> documents);
    //void DisplayNasErrors(List<string> errores);

}
