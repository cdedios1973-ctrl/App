using System;
using ERP.Domain.Queries;

namespace ERP.Application.Authentication.LoginService;

public interface ILoginService
{
    void Execute(UserLoginQueryDto userToLogin);

}
