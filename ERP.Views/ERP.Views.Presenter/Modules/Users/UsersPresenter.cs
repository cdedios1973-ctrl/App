using ERP.Application.Common;
using ERP.Application.Modules.Users;
using ERP.Application.Modules.Users.Service;
using System;

namespace ERP.Views.Presenter.Modules.Users;
public class UsersPresenter
{
    private readonly IUserWriteService _userService;
    // TODO : Interfaz para la vista IUserView -> CRUD + Cerrar.

    public UsersPresenter(IUserWriteService userService)
    {
        if(userService == null)
            throw new ArgumentNullException(nameof(userService));

        this._userService = userService;
    }
    
    /// <summary>
    /// 
    /// </summary>
    public void ExecuteRegister(UserDto userRawData)
    {

        OperationResult result = _userService.InsertUser(userRawData);

        if (result.IsSuccess)
        {
            // this._view.
            // Todo fue bien: avisar a la vista de que se guardó
        }
        else
        {
            // Algo falló: pasar result.Errors a la vista para pintarlos
        }
    }
}