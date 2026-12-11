using System;

using ERP.Application.Common;
using ERP.Application.Modules.MasterData.Users;
using ERP.Application.Modules.Nas;
using ERP.Application.Modules.Nas.Service;
using ERP.Domain.Interfaces.Authentication;
using ERP.Views.Presenter.Modules.Nas;
using ERP.Application.Modules.MasterData.Rol;
using ERP.Application.Modules.MasterData.Rol.Service;
using ERP.Application.Modules.MasterData.Users.Service;

/// <summary>
/// 
/// </summary>
namespace ERP.Views.Presenter.Modules.Users;

public sealed class UsersPresenter
{
    private readonly IUsersView _view;
    private readonly ISessionContext _sessionContext;
    private readonly IUserReadService _userReadService;
    private readonly IUserWriteService _userWriteService;
    private readonly IRolesReadService _rolesReadService;
    private readonly INasModuleView _nasModuleView;
    private readonly INasReadService _nasReadService;

    public UsersPresenter(IUsersView userView,
        ISessionContext sessionContext,
        IUserWriteService userWriteService, IUserReadService userReadService,
        IRolesReadService rolesReadService,
        INasModuleView nasModuleView, INasReadService nasReadService) // <--
    {
        this._view = userView ?? throw new ArgumentNullException(nameof(userView));
        this._sessionContext = sessionContext ?? throw new UnauthorizedAccessException(nameof(sessionContext));
        this._userReadService = userReadService ?? throw new ArgumentNullException(nameof(userReadService));
        this._userWriteService = userWriteService ?? throw new ArgumentNullException(nameof(userWriteService));
        this._rolesReadService = rolesReadService ?? throw new ArgumentNullException(nameof(rolesReadService));
        this._nasModuleView = nasModuleView ?? throw new ArgumentNullException(nameof(nasModuleView)); // <--
        this._nasReadService = nasReadService ?? throw new ArgumentNullException(nameof(nasReadService)); // <--

        this._view.SelectDoubleClick += OnSelectDoubleClick;
        this._view.SaveClick += OnSaveClick;
        this._view.DeleteClick += OnDeleteClick;
        this._view.ApplyFilterClick += OnApplyFilter;
        this._view.ViewLoaded += OnViewLoaded;
        this._view.ViewClosed += OnViewClosed;
    }

    private void OnViewLoaded(object? sender, EventArgs e)
    {
        var users = this._userReadService.SearchUsers(new UserFilterDto(0, 0, true, null, null));
        var roles = this._rolesReadService.SearchRoles(new RolesFilterDto(0, "%", ""));

        if (roles == null || roles.Count <= 0)
            this._view.DisplayErrors(["Debe de existir roles antes de Usuarios"]);

        this._view.SetUsers(users);
        this._view.SetRoles(roles);
    }

    private void OnViewClosed(object? sender, EventArgs e)
    {
        this._view.SaveClick -= OnSaveClick;
        this._view.DeleteClick -= OnDeleteClick;
        this._view.ApplyFilterClick -= OnApplyFilter;
        this._view.ViewLoaded -= OnViewLoaded;
        this._view.ViewClosed -= OnViewClosed;
        this._view.SelectDoubleClick -= OnSelectDoubleClick;
    }

    private void OnApplyFilter(object? sender, EventArgs e)
    {
        var filteredUsers = this._userReadService.SearchUsers(new UserFilterDto(0, 0, this._view.FilterActive, null, this._view.FilterSurname?.Trim()));
        this._view.SetUsers(filteredUsers);
    }

    // TODO : Cambiar operativa de acceso al NAS, solo mostrara la cuenta de documentos asociados
    //      punto 1 : ya indicara que tiene documentos relacionados
    //      punto 2 : la pantalla se vera menos cargada
    //      punto 3 : ya se puede implementar el modulo de acceso a documentos de forma independiente.
    private async void OnSelectDoubleClick(object? sender, EventArgs e) // <--
    {
        try
        {
            string countryIdentity = this._view.CountryIdentity;
            List<NasDocumentDto> documents = await this._nasReadService.SearchDocumentAsync(new NasFilterDto(countryIdentity, "Users")); // <--
            this._nasModuleView.SetNasDocuments(documents);
        }
        catch (Exception ex) 
        {
            this._view.DisplayErrors(["Error al acceder al NAS.\r", ex.Message]);
        }
    }


    private void OnSaveClick(object? sender, EventArgs e)
    {
        try
        {
            var dto = MapRawData(this._view);
            OperationResult? result;

            if (this._view.UserId == 0)
                result = this._userWriteService.InsertUser(dto);
            else
                result = this._userWriteService.UpdateUser(dto);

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
            var deleteUser = MapRawData(this._view);
            OperationResult result = this._userWriteService.DeleteUser(deleteUser);
            if (!result.IsSuccess)
                this._view.DisplayErrors(result.Errors);
        }
        catch (Exception ex)
        {
            this._view.DisplayErrors(["Error inesperado: " + ex.Message ]);
        }
    }

    private static UserDto MapRawData(IUsersView view)
    {
        return new UserDto(
            id: view.UserId,
            name: view.User_Name.Trim(),
            surname: view.Surname.Trim(),
            address: view.Address.Trim(),
            countryIdentity: view.CountryIdentity.Trim(),
            fk_role: view.SelectedRoleId,
            isActive: view.IsActive
            );
    }
}