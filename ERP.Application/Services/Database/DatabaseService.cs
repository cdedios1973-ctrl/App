using System;
using ERP.Application.Interfaces.Persistence;
using ERP.Domain.Interfaces.Security;

namespace ERP.Application.Services.Database;

public class DatabaseService : IDatabaseService
{
    private readonly IEnvironmentContext _environmentContext;
    private readonly ICreateRepository _createRepository;

    public DatabaseService(IEnvironmentContext environmentContext, ICreateRepository createRepository)
    {
        this._environmentContext = environmentContext;
        this._createRepository = createRepository;
    }

    public bool DatabaseCreate()
    {
        if (string.IsNullOrWhiteSpace(this._environmentContext.GetMachineIdentity()))
            throw new UnauthorizedAccessException("No se ha identificado el PC.");

        return this._createRepository.SQLiteCreate();
    }
}
