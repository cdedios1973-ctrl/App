using System;
using System.Security;
using ERP.Application.Common;
using ERP.Application.Modules.Users.Repository;
using ERP.Domain.Entity;
using ERP.Domain.Interfaces.Authentication;

// TODO : DONE, need test : Antes de insertar Comprobar que no existe el usuario (NIF/CIF o identificador único),
//          aunque debe estar protegido por la constrain, evitar el salto en el autonumerico.

namespace ERP.Application.Modules.Users.Service;

public sealed class UserWriteService : IUserWriteService
{
    private readonly ISessionContext _sessionContext;
    private readonly IUserWriteRepository _userRepository;
    private readonly IUserReadRepository _userReadRepository;

    // TODO : DONE, need test  : Inyectar el IUserReadRepository para poder buscar si existe el campo clave antes de insertar.
    public UserWriteService(ISessionContext sessionContext, IUserWriteRepository userReposity, IUserReadRepository userReadRepository)
    {
        this._sessionContext = sessionContext ?? throw new SecurityException(nameof(sessionContext));
        this._userRepository = userReposity ?? throw new ArgumentNullException(nameof(userReposity));
        this._userReadRepository = userReadRepository ?? throw new ArgumentNullException(nameof(userReadRepository));
    }

    public OperationResult InsertUser(UserDto user)
    {
        if(this._sessionContext.GetCurrentUserId() <= 0)
            return OperationResult.Failure("Usuario sin permisos");

        var validation = CheckDtoValidation(user);
        if (validation.Count > 0)
            return OperationResult.Failure(validation);

        if((this._userReadRepository.SearchByCountryIdentity(new UserFilterDto(0, 0, null, null, null, null, user.CountryIdentity))))
            return OperationResult.Failure("Ya existe un usuario con este Identificador.");

        User userEntity = new User(user.Id, user.Name, user.Surname, user.Address, user.CountryIdentity, user.Fk_Role, user.Active);
        bool suceess = this._userRepository.Insert(userEntity);

        return suceess
            ? OperationResult.Success()
            : OperationResult.Failure("No se pudo guardar el usuario en la base de datos.");
    }

    public OperationResult UpdateUser(UserDto user)
    {
        if (this._sessionContext.GetCurrentUserId() <= 0)
            return OperationResult.Failure("Usuario sin permisos");

        var validation = CheckDtoValidation(user);
        if (validation.Count > 0)
            return OperationResult.Failure(validation);

        // TODO : bloquear en la vista los datos que no son editables,
        // ademas en repositorio se elimina del sqlitecommand los campos no editables.
        var entity = new User(user.Id, user.Name, user.Surname, user.Address, user.CountryIdentity, user.Fk_Role, user.Active);
        bool suceess = this._userRepository.Update(entity);

        return suceess
            ? OperationResult.Success()
            : OperationResult.Failure("No se pudo guardar en la base de datos.");
    }

    public OperationResult DeleteUser(UserDto user)
    {
        if (this._sessionContext.GetCurrentUserId() <= 0)
            return OperationResult.Failure("Usuario sin permisos");

        if (user == null || user.Id <= 0)
            return OperationResult.Failure("El usuario seleccionado no es válido para eliminar.");

        bool suceess = false;
        if (user.Id > 0)
        {
            User userEntity = new User(user.Id, user.Name, user.Surname, user.Address, user.CountryIdentity, user.Fk_Role, user.Active);
            suceess = this._userRepository.Delete(userEntity);
        }
        return suceess ? OperationResult.Success() : OperationResult.Failure("No se pudo guardar en la base de datos.");
    }

    private static List<string> CheckDtoValidation(UserDto user)
    {
        var errors = new List<string>();
        if (user == null)
        {
            errors.Add("Los datos del usuario no pueden ser nulos.");
            return errors;
        }
        if (string.IsNullOrWhiteSpace(user.Name))
            errors.Add("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(user.Surname))
            errors.Add("El apellido es obligatorio.");

        if (string.IsNullOrWhiteSpace(user.CountryIdentity))
            errors.Add("El 'DNI / NIF / CIF' es obligatorio.");

        return errors;
    }
}