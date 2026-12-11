using System;
using ERP.Application.Common;
using ERP.Application.Modules.MasterData.Rol;
using ERP.Application.Modules.MasterData.Rol.Service;
using ERP.Domain.Interfaces.Authentication;

/// <summary>
/// Presenter de la tabla Roles
/// </summary>
namespace ERP.Views.Presenter.Modules.Rol;

public sealed class RolPresenter
{
    private readonly IRolView _view;
    private readonly IRolesReadService _rolesReadService;
    private readonly IRolesWriteService _rolesWriteService;

    public RolPresenter(IRolView userView, ISessionContext sessionContext,
        IRolesReadService rolesReadService, IRolesWriteService rolesWriteService)
    {
        if(!sessionContext.IsAuthenticated)
            throw new UnauthorizedAccessException(nameof(sessionContext));

        this._view = userView ?? throw new ArgumentNullException(nameof(userView));
        this._rolesReadService = rolesReadService ?? throw new ArgumentNullException(nameof(rolesReadService));
        this._rolesWriteService = rolesWriteService ?? throw new ArgumentNullException(nameof(rolesWriteService));

        this._view.SaveClick += OnSaveClick;
        this._view.DeleteClick += OnDeleteClick;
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
        this._view.ViewLoaded -= OnViewLoaded;
        this._view.ViewClosed -= OnViewClosed;
    }

    private void OnSaveClick(object? sender, EventArgs e)
    {
        try
        {
            var rol = MapRawData(this._view);
            OperationResult? result;
            if (this._view.RolId == 0)
                result = this._rolesWriteService.InsertRol(rol);
            else
                result = this._rolesWriteService.UpdateRol(rol);
            if (!result.IsSuccess)
                this._view.DisplayErrors(result.Errors);
        }
        catch (Exception ex)
        {
            this._view.DisplayErrors([$"Error inesperado: {ex.Message}"]);
        }
    }

    private void OnDeleteClick(object? sender, EventArgs e)
    {
        try
        {
            var rol = MapRawData(this._view);
            OperationResult result = this._rolesWriteService.DeleteRol(rol);
            if (!result.IsSuccess)
                this._view.DisplayErrors(result.Errors);
        }
        catch (Exception ex)
        {
            this._view.DisplayErrors([$"Error inesperado: {ex.Message}"]);
        }
    }

    private static RolesDto MapRawData(IRolView view)
    {
        return new RolesDto(
            id: view.RolId,
            name: view.RolName.Trim(),
            description: view.RolDescription,
            nasCanRead:  view.RolNasCanRead,
            nasCanWrite: view.RolNasCanWrite );
    }
}