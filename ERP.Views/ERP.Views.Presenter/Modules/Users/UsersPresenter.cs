using System;
using ERP.Application.Modules.Users;
using ERP.Application.Modules.Users.Service;

namespace ERP.Views.Presenter.Modules.Users;
public class UsersPresenter
{
    private readonly IUserWriteService _userService;
    // TODO : Interfaz para la vista IUserView -> CRUD + Cerrar.

    public UsersPresenter(IUserWriteService userService)
    {
        if(userService == null)
            throw new ArgumentNullException(nameof(userService));

        _userService = userService;
    }

    // TODO : Mover la validacion a Application.
    /// <summary>
    /// Procesa el registro acumulando estados en una lista.
    /// </summary>
    public List<string> ExecuteRegister(UserDto userRawData)
    {
        var errors = new List<string>();

        // 1. Validaciones en memoria (Fail-Fast de negocio)
        if (userRawData == null)
        {
            errors.Add("Los datos del usuario no pueden ser nulos.");
            return errors;
        }

        if (string.IsNullOrWhiteSpace(userRawData.Name))
            errors.Add("El nombre es obligatorio.");

        if (string.IsNullOrWhiteSpace(userRawData.Surname))
            errors.Add("El apellido es obligatorio.");

        // Si hay errores de entrada, frena antes de tocar la red local
        if (errors.Count > 0)
            return errors;

        // 2. Persistencia protegida contra fallos físicos de la intranet
        try
        {
            bool success = _userService.InsertUser(userRawData);

            if (success)
                errors.Add("Operacion de guardado correcto.");
            else
                errors.Add("Operacion de guardado incorrecto: El servidor rechazó el registro.");
        }
        catch (Exception ex)
        {
            errors.Add("Operacion de guardado incorrecto: " + ex.Message);
        }
        return errors;
    }
}