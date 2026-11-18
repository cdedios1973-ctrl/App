using System;
using ERP.Application.Interfaces.LoginService;
using ERP.Application.Interfaces.Persistence;
using ERP.Application.Security;
using ERP.Domain.Interfaces.Security;
using ERP.Domain.Queries;

namespace ERP.Application.Services;

// TODO : Crear carpeta Application/Exceptions // Excepción Personalizada de Negocio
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

        var result = _authRepository.Find(user);

        if (result == null || !PasswordHasher.Verify(user.Password, result.PasswordHash) ||
            result.MachineName != this._environmentContext.GetMachineIdentity())
            throw new BusinessRuleException("El usuario o la contraseña no son válidos.");

        this._sessionContext.SetUser(result.UserId, result.UserName, result.MachineName);
    }
}
