using ERP.Application.Common;
using ERP.Domain.Queries;
using System;

namespace ERP.Application.Authentication.LoginService;

public interface ILoginService
{
    OperationResult Execute(UserLoginQueryDto userToLogin);

}
