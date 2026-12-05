using System;
using ERP.Application.Authentication.Dto;

namespace ERP.Application.Authentication.Repository;

public interface IAuthUserReadRepository
{
    public AuthUserDto? Find(UserLoginQueryDto userToLogin);

}