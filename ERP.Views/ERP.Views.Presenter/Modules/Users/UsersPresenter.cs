using System;
using ERP.Application.Common;
using ERP.Application.Modules.Users;
using ERP.Application.Modules.Users.Service;
using ERP.Domain.Interfaces.Authentication;

namespace ERP.Views.Presenter.Modules.Users;
public class UsersPresenter
{
    private readonly IUsersView _view;
    private readonly ISessionContext _sessionContext;
    private readonly IUserWriteService _userWriteService;
    private readonly IUserReadService _userReadService;

    public UsersPresenter(IUsersView userView, ISessionContext sessionContext, IUserWriteService userWriteService, IUserReadService userReadService)
    {
        if(userWriteService == null)
            throw new ArgumentNullException(nameof(userWriteService));
        if(sessionContext == null)
            throw new UnauthorizedAccessException(nameof(sessionContext));

        this._view = userView;
        this._sessionContext = sessionContext;
        this._userReadService = userReadService;
        this._userWriteService = userWriteService;

        _view.ApplyFilterClick += OnApplyFilter;
    }

    // TODO: el sessionContext para los permisos.

    private void OnApplyFilter(object? sender, EventArgs e)
    {
        // 1. Lee los datos actuales desde la Vista (usando los GET)
        string filter = this._view.FilterText;
        int onlyActive = this._view.OnlyActiveUsers;

        // 2. Llama a la lógica de negocio / base de datos
        var filteredUsers = this._userReadService.GetUsers(filter, onlyActive);

        // 3. Envía el resultado de vuelta a la Vista (usando el método SET/UI)
        this._view.SetUsersList(filteredUsers);
    }

    /// <summary>
    /// 
    /// </summary>
    public void ExecuteRegister(UserDto userRawData)
    {

        OperationResult result = this._userWriteService.InsertUser(userRawData);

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