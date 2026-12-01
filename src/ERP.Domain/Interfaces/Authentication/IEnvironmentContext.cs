using System;

namespace ERP.Domain.Interfaces.Authentication;

public interface IEnvironmentContext
{
    string? GetMachineIdentity();
    string? GetCurrentUserIdentity();

}
