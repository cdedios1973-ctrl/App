using System;

namespace ERP.Domain.Interfaces.Authentication;

public interface IEnvironmentContext
{
    public string? GetMachineIdentity();
    public string? GetCurrentUserIdentity();

}
