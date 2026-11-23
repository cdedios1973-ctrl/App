using ERP.Application.Authentication.Repository;
using ERP.Application.Common;
using ERP.Application.Modules.Users;
using ERP.Application.Security;
using ERP.Domain.Interfaces.Authentication;
using ERP.Domain.Queries;
using System;

namespace ERP.Application.Authentication.LoginService;

public class LoginService : ILoginService
{
    private readonly IAuthUserReadRepository _authRepository;
    private readonly IEnvironmentContext _environmentContext;
    private readonly ISessionContext _sessionContext;

    public LoginService(IAuthUserReadRepository authRepository, ISessionContext sessionContext, IEnvironmentContext environmentContext)
    {
        _authRepository = authRepository;
        _sessionContext = sessionContext;
        _environmentContext = environmentContext;
    }

    public OperationResult Execute(UserLoginQueryDto user)
    {
        const string INCORRECT_CREDENTIALS = "Credenciales incorrectas.";
        
        if (string.IsNullOrWhiteSpace(user.UserName) || string.IsNullOrWhiteSpace(user.Password))
            return OperationResult.Failure("Debe rellenar los campos 'Usuario' y 'Contraseña'.");

        var result = this._authRepository.Find(user);

        if (result == null || !PasswordHasher.Verify(user.Password, result.PasswordHash) || result.MachineName != this._environmentContext.GetMachineIdentity())
            return OperationResult.Failure(INCORRECT_CREDENTIALS);

        this._sessionContext.SetUser(result.UserId, result.UserName, result.MachineName);
        return OperationResult.Success();

    }
}
