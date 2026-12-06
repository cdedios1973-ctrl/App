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
    private readonly INasSessionContext _nasSessionContext; // <- quitar

    // TODO : Quitar el INasSessionContext nasSessionContext al implementar el login pasivo NAS.
    public LoginService(IAuthUserReadRepository authRepository, 
        ISessionContext sessionContext, IEnvironmentContext environmentContext,
        INasSessionContext nasSessionContext) // <- quitar
    {
        this._authRepository = authRepository ?? throw new ArgumentException(nameof(authRepository));
        this._environmentContext = environmentContext ?? throw new ArgumentException(nameof(environmentContext));
        this._sessionContext = sessionContext;
        this._nasSessionContext = nasSessionContext;
    }

    public OperationResult Execute(UserLoginQueryDto userToLogin)
    {
        const string INCORRECT_CREDENTIALS = "Credenciales incorrectas.";
        
        if (string.IsNullOrWhiteSpace(userToLogin.UserName) || string.IsNullOrWhiteSpace(userToLogin.Password))
            return OperationResult.Failure("Debe rellenar los campos 'Usuario' y 'Contraseña'.");

        var result = this._authRepository.Find(userToLogin);

        if (result == null || !PasswordHasher.Verify(userToLogin.Password, result.PasswordHash) || result.MachineName != this._environmentContext.GetMachineIdentity())
            return OperationResult.Failure(INCORRECT_CREDENTIALS);

        this._sessionContext.SetUser(result.UserId, result.UserName, result.MachineName, result.Fk_Role);
        
        // TODO : como ya tengo los permisos por rol, buscar en esa tabla, de momento en demo.
        //      cambiar a servicio de login NAS.
        this._nasSessionContext.SetNasPermissions("/", canRead: true, canWrite: true); // <- quitar

        return OperationResult.Success();

    }
}
