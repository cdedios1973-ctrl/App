using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ERP.Application.Modules.Nas.Repository;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Modules.Nas.Service;

public sealed class NasReadService : INasReadService
{
    private readonly INasSessionContext _nasSessionContext;
    private readonly INasReadRepository _nasReadRepository;

    public NasReadService(INasSessionContext nasSessionContext, INasReadRepository nasReadRepository)
    {
        this._nasSessionContext = nasSessionContext ?? throw new ArgumentNullException(nameof(nasSessionContext));
        this._nasReadRepository = nasReadRepository ?? throw new ArgumentNullException(nameof(nasReadRepository));
    }

    public async Task<List<NasDocumentDto>> SearchDocumentAsync(NasFilterDto filter)
    {
        this._nasSessionContext.EnsureReadAccess();
        if (string.IsNullOrWhiteSpace(filter.EntityIdentity))
            throw new ArgumentNullException(nameof(filter));

        return await this._nasReadRepository.SearchByEntityIdentityAsync(filter);
    }
}

