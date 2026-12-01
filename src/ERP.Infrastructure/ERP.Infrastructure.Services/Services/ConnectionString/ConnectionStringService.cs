using System;

using ERP.Domain.Entity.AppConfig;
using ERP.Application.Common.Interfaces;

namespace ERP.Infrastructure.Services;

public class SqliteConnectionStringService : IConnectionStringService
{
    private readonly IDatabaseConfig _dbConfig;

    public SqliteConnectionStringService(IDatabaseConfig dbConfig)
    {
        this._dbConfig = dbConfig;
    }

    public string GetConnectionString() 
    {
        return this._dbConfig.ConnectionStrings.SqliteConnectionString;
    }
}
