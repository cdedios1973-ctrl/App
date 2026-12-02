using System;

using ERP.Application.Authentication.Dto;
using ERP.Application.Authentication.Repository;
using ERP.Application.Common;
using ERP.Application.Security;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Application.Authentication.LoginService;

public class LoginService : ILoginService
{
    private readonly IAuthUserReadRepository _authRepository;
    private readonly IEnvironmentContext _environmentContext;
    private readonly ISessionContext _sessionContext;

    public LoginService(IAuthUserReadRepository authRepository, ISessionContext sessionContext, IEnvironmentContext environmentContext)
    {
        this._authRepository = authRepository ?? throw new ArgumentException(nameof(authRepository));
        this._environmentContext = environmentContext ?? throw new ArgumentException(nameof(environmentContext));
        this._sessionContext = sessionContext;
    }

    public OperationResult Execute(UserLoginQueryDto user)
    {
        const string INCORRECT_CREDENTIALS = "Credenciales incorrectas.";
        
        if (string.IsNullOrWhiteSpace(user.UserName) || string.IsNullOrWhiteSpace(user.Password))
            return OperationResult.Failure("Debe rellenar los campos 'Usuario' y 'Contraseña'.");

        var result = this._authRepository.Find(user);

        if (result == null || !PasswordHasher.Verify(user.Password, result.PasswordHash) || result.MachineName != this._environmentContext.GetMachineIdentity())
            return OperationResult.Failure(INCORRECT_CREDENTIALS);

        this._sessionContext.SetUser(result.UserId, result.UserName, result.MachineName, result.Fk_Role);
        return OperationResult.Success();

    }
}
