using System;
using ERP.Application.Common;
using ERP.Application.Authentication.Dto;

namespace ERP.Application.Authentication.LoginService;

public interface ILoginService
{
    OperationResult Execute(UserLoginQueryDto userToLogin);

}
