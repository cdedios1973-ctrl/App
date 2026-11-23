using ERP.Application.Authentication.Dto;
using ERP.Application.Authentication.Repository;
using ERP.Application.Security;
//using ERP.Domain.Entity;
using ERP.Domain.Interfaces.Authentication;
using ERP.Domain.Queries;
using System;

namespace ERP.Application.Authentication.LoginService;

// TODO : Cambiar BusinessRuleException por OperationResult.
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message) { }
}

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

    public void Execute(UserLoginQueryDto user)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(user.UserName))
            errors.Add("El campo 'Usuario' es obligatorio.");

        if (string.IsNullOrWhiteSpace(user.Password))
            errors.Add("El campo 'Contraseña' es obligatorio.");

        if (errors.Any())
        {
            string msg = string.Join(Environment.NewLine, errors);
            throw new BusinessRuleException(msg);
        }

        var result = this._authRepository.Find(user);

        if (result == null)
            throw new BusinessRuleException("El usuario o la contraseña no son válidos.");

        this.ValidateUSer(result, user);

    }
    private void ValidateUSer(AuthUserDto result, UserLoginQueryDto user)
    {
        if (result == null || !PasswordHasher.Verify(user.Password, result.PasswordHash) ||
            result.MachineName != this._environmentContext.GetMachineIdentity())
            throw new BusinessRuleException("El usuario o la contraseña no son válidos.");

        this._sessionContext.SetUser(result.UserId, result.UserName, result.MachineName);
    }

    private void ValidateUserAtC(AuthUserDto result, UserLoginQueryDto user)
    {
        // Preparamos el struct plano en el Stack (cero asignaciones en Heap)
        var nativeRequest = new UserLoginNative { UserId = result.UserId };
        UserLoginNative.SetString(nativeRequest.UserName, result.UserName);
        UserLoginNative.SetString(nativeRequest.PasswordInput, user.Password); 
        UserLoginNative.SetString(nativeRequest.PasswordStored, result.PasswordHash);
        UserLoginNative.SetString(nativeRequest.MachineAllowed, result.MachineName);
        // Ejecutamos el núcleo en C puro por referencia
        int status = NativeSecurityBridge.ValidarLogin(ref nativeRequest);
        if (status != 0)
            throw new BusinessRuleException("El usuario o la contraseña no son válidos.");

        this._sessionContext.SetUser(result.UserId, result.UserName, result.MachineName);
    }

}
