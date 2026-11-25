using System;
using ERP.Application.Common;
using ERP.Application.Modules.Users;
using ERP.Application.Modules.Users.Service;
using ERP.Domain.Interfaces.Authentication;

/// <summary>
/// 
/// </summary>
namespace ERP.Views.Presenter.Modules.Users;

public sealed class UsersPresenter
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

        this._view.ApplyFilterClick += OnApplyFilter;
    }

    // TODO: el sessionContext para los permisos.
    // TODO: arreglar los nombres de los filtros.
    private void OnApplyFilter(object? sender, EventArgs e)
    {
        string filter = this._view.FilterText; // este es nombre?
        bool active = this._view.OnlyActiveUsers;

        var filteredUsers = this._userReadService.SearchUsers(new UserFilterDto(active));

        this._view.SetUsersList(filteredUsers);
    }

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