//using Microsoft.IdentityModel.Tokens;
using System;
using ERP.Domain.Entity;
using ERP.Application.DTO;
using ERP.Application.Interfaces.EntityService;
using ERP.Application.Interfaces.Persistence;

// TODO : Aqui es donde debo implementar la seguridad
// TODO : Antes de insertar Comprobar que no existe el usuario (NIF/CIF o identificador único), aunque debe estar protegido por la constrain, evitar el salto en el autonumerico.
namespace ERP.Application.Services.Entities;

internal sealed class UserService : IUserService
{
    private const string INCORRECT_PARAM = "Parámetros incorrectos.";
    private readonly IUserWriteRepository _userRepository;

    public UserService(IUserWriteRepository userReposity)
    {
        if (userReposity == null)
            throw new ArgumentNullException(nameof(userReposity));

        _userRepository = userReposity;
    }

    public bool InsertUser(UserDto user)
    {
        if (user == null)
            throw new ArgumentException(nameof(user), INCORRECT_PARAM);

        // Si hubiese que realizar calculos seria aqui.
        User userEntity = new User(user.Id, user.Name, user.Surname, user.Address, user.CountryIdentity);
        return this._userRepository.Insert(userEntity);
    }

    public bool UpdateUser(UserDto user)
    {
        if (user == null)
            throw new ArgumentException(nameof(user), INCORRECT_PARAM);

        // TODO : Comprobar que campos son los obigatorios y cuales no se deben de cambiar, p.e. NIF o identificativo único

        User userEntity = new User(user.Id, user.Name, user.Surname, user.Address, user.CountryIdentity);
        return this._userRepository.Update(userEntity);
    }

    public bool DeleteUser(UserDto user)
    {
        if (user == null)
            throw new ArgumentException(nameof(user), INCORRECT_PARAM);

        bool isSuccess = false;
        if (user.Id > 0)
        {
            User userEntity = new User(user.Id, user.Name, user.Surname, user.Address, user.CountryIdentity);
            isSuccess = this._userRepository.Delete(userEntity);
        }
        return isSuccess;
    }
}