using System;

/// <summary>
/// FilterDto de la tabla maestra 'User' (Vista).
/// </summary>

namespace ERP.Application.Modules.MasterData.Users;

public sealed record class UserFilterDto
{
    public long Id { get; init;}
    public string? Name { get; init; }
    public string? Surname { get; init; }
    public string? Address { get; init; }
    public string? CountryIdentity { get; init; }
    public long Fk_Role { get; init; }
    public bool? IsActive { get; init; }

    /// <summary>
    /// Inicializa una nueva instancia de la clase <see cref="UserFilterDto"/>.
    /// </summary>
    /// <param name="id">User.Id (PK)</param>
    /// <param name="name">User.Name (++)</param>
    /// <param name="surname">User.Surname (++)</param>
    /// <param name="address">User.Address</param>
    /// <param name="countryIdentity">User.CountryIdentity (*)</param>
    /// <param name="fk_role">User.Fk_Role</param>
    /// <param name="isActive">User.IsActive</param>
    public UserFilterDto(
        long id = 0, long fk_role = 0,
        bool? isActive = null,
        string? name = null, 
        string? surname = null, 
        string? address = null, 
        string? countryIdentity = null) 
    {
        this.Id = id;
        this.Fk_Role = fk_role;
        this.IsActive = isActive;
        this.Name = name;
        this.Surname = surname;
        this.Address = address;
        this.CountryIdentity = countryIdentity;
    }
}