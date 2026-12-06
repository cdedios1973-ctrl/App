using System;
using System.Collections.Generic;
using ERP.Application.Modules.Nas.Repository;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Modules.Nas.Service;
internal sealed class NasReadService : INasReadService
{
    private readonly INasSessionContext _nasSessionContext;
    private readonly INasReadRepository _nasReadRepository;

    public NasReadService(INasSessionContext nasSessionContext, INasReadRepository nasReadRepository)
    {
        this._nasSessionContext = nasSessionContext ?? throw new ArgumentNullException(nameof(nasSessionContext));
        this._nasReadRepository = nasReadRepository ?? throw new ArgumentNullException(nameof(nasReadRepository));
    }

    // TODO: Validacion del permiso especial
    //          Voy a poner columna en UserLogin si tiene acceso al NAS.
    //          Registrar en incio de aplicacion (ApplicationStart)
    public List<NasDocumentDto> SearchDocument(NasFilterDto filter)
    {
        this._nasSessionContext.EnsureReadAccess();
        if (string.IsNullOrWhiteSpace(filter.EntityIdentity))
            throw new ArgumentNullException(nameof(filter));

        return this._nasReadRepository.SearchByEntityIdentity(filter);
    }
}

