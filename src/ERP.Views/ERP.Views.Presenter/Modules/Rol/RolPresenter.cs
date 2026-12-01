using System;
using ERP.Application.Common;
using ERP.Application.Modules.Rol;
using ERP.Application.Modules.Rol.Service;
using ERP.Domain.Interfaces.Authentication;

/// <summary>
/// 
/// </summary>
namespace ERP.Views.Presenter.Modules.Rol;

// TODO : IRolesWriteService, RolesWriteService + Persistencia

public sealed class RolPresenter
{
    private readonly IRolView _view;
    private readonly ISessionContext _sessionContext;
    private readonly IRolesReadService _rolesReadService;
    //private readonly IRolesWriteService _rolesWriteService;

    public RolPresenter(IRolView userView, ISessionContext sessionContext,
        IRolesReadService rolesReadService) //, IRolesWriteService rolesWriteService)
    {
        this._view = userView ?? throw new ArgumentNullException(nameof(userView));
        this._sessionContext = sessionContext ?? throw new UnauthorizedAccessException(nameof(sessionContext));
        this._rolesReadService = rolesReadService ?? throw new ArgumentNullException(nameof(rolesReadService));
        //this._rolesWriteService = rolesWriteService ?? throw new ArgumentNullException(nameof(rolesWriteService));

        this._view.SaveClick += OnSaveClick;
        this._view.DeleteClick += OnDeleteClick;
        //this._view.ApplyFilterClick += OnApplyFilter;
        this._view.ViewLoaded += OnViewLoaded;
        this._view.ViewClosed += OnViewClosed;
    }

    private void OnViewLoaded(object? sender, EventArgs e)
    {
        var roles = this._rolesReadService.SearchRoles(new RolesFilterDto(0, "%", ""));
        this._view.SetRoles(roles);
    }

    private void OnViewClosed(object? sender, EventArgs e)
    {
        this._view.SaveClick -= OnSaveClick;
        this._view.DeleteClick -= OnDeleteClick;
        //this._view.ApplyFilterClick -= OnApplyFilter;
        this._view.ViewLoaded -= OnViewLoaded;
        this._view.ViewClosed -= OnViewClosed;
    }

    /*
    private void OnApplyFilter(object? sender, EventArgs e)
    {
        var filteredUsers = this._userReadService.SearchUsers(new UserFilterDto(0, 0, this._view.FilterActive, null, this._view.FilterSurname?.Trim()));
        this._view.SetUsers(filteredUsers);
    }
    */

    //private async void OnSaveClick(object? sender, UserDto userDto)
    private void OnSaveClick(object? sender, EventArgs e)
    {
        try
        {
            var dto = MapRawData(this._view);
            OperationResult? result;

            /*
            if (this._view.RoleId == 0)
                result = this._roleWriteService.InsertRole(dto);
            else
                result = this._roleWriteService.UpdateRole(dto);
            if (!result.IsSuccess)
                this._view.DisplayErrors(result.Errors);
            */
        }
        catch (Exception ex)
        {
            this._view.DisplayErrors(new List<string> { "Error inesperado: " + ex.Message });
        }
    }

    private void OnDeleteClick(object? sender, EventArgs e)
    {
        try
        {
            var deleteUser = MapRawData(this._view);
            /*
            OperationResult result = this._userWriteService.DeleteUser(deleteUser);
            if (!result.IsSuccess)
                this._view.DisplayErrors(result.Errors);
            */
        }
        catch (Exception ex)
        {
            this._view.DisplayErrors(new List<string> { "Error inesperado: " + ex.Message });
        }
    }

    private static RolesDto MapRawData(IRolView view)
    {
        return new RolesDto(
            id: view.Role_Id,
            name: view.Role_Name.Trim(),
            description: view.Description
            );
    }
}