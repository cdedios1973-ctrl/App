using System;
using System.Collections.Generic;
using ERP.Application.Modules.Nas;
using ERP.Application.Modules.Nas.Service;
using ERP.Application.Modules.Nas.Repository;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Infrastructure.Services;
internal sealed class NasReadService : INasReadService
{
    private readonly ISessionContext _sessionContext;
    private readonly INasReadRepository _nasReadRepository;

    public NasReadService(ISessionContext sessionContext, INasReadRepository nasReadRepository)
    {
        this._sessionContext = sessionContext ?? throw new ArgumentNullException(nameof(sessionContext));
        this._nasReadRepository = nasReadRepository ?? throw new ArgumentNullException(nameof(nasReadRepository));
    }

    // TODO: Validacion del permiso especial
    //          Voy a poner columna en UserLogin si tiene acceso al NAS.
    //          Implementar un permiso especial para poder acceder al repositorio de documentacion NAS
    //          Registrar en incio de aplicacion (ApplicationStart)
    public List<NasDocumentDto> SearchDocument(NasFilterDto filter)
    {
        if (!this._sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException("El usuario no tiene permisos para acceder a este área, contacte con el Administrador del sistema.");
        
        //if (!this._sessionContext.HasNasAccess)
        //    throw new UnauthorizedAccessException("No tienes permisos (NasAccess) para consultar documentos del NAS.");

        if (string.IsNullOrWhiteSpace(filter.EntityIdentity))
            throw new ArgumentNullException(nameof(filter));

        return this._nasReadRepository.SearchByEntityIdentity(filter);
    }
}

