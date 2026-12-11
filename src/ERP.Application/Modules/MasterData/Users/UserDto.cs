using System;

/// <summary>
/// Modelo Visual Studio versiones anteriores
/// DTO de la tabla maestra 'User' (Vista).
/// Nota de diseño: Se conserva este formato clásico (readonly + get con campos privados) como referencia histórica. 
/// En la refactorización final hacia Native AOT, se migra hacia record class con init para eliminar la necesidad de reflexión dinámica y suprimir el atributo 
/// [Serializable] obsoleto
/// </summary>

namespace ERP.Application.Modules.MasterData.Users;

//[Serializable()]
public sealed class UserDto
{
    private readonly long _id = 0;
    private readonly string _name;
    private readonly string _surname;
    private readonly string _address;
    private readonly string _countryIdentity;
    private readonly long _fk_role;
    private readonly bool _isActive;
    public long Id
    { get { return this._id; } }
    public string Name
    { get { return this._name; } }
    public string Surname
    { get { return this._surname; } }
    public string Address
    { get { return this._address; } }
    public string CountryIdentity
    { get { return this._countryIdentity; } }
    public long Fk_Role
    { get { return this._fk_role; } }
    public bool IsActive
    { get { return this._isActive; } }

    /// <summary>
    /// Inicializa una nueva instancia de la clase <see cref="UserDto"/>.
    /// </summary>
    /// <param name="id">User.Id (PK)</param>
    /// <param name="name">User.Name (++)</param>
    /// <param name="surname">User.Surname (++)</param>
    /// <param name="address">User.Address</param>
    /// <param name="countryIdentity">User.CountryIdentity (*)</param>
    /// <param name="fk_role">User.Fk_Role</param>
    /// <param name="isActive">User.IsActive</param>
    public UserDto(long id, string name, string surname, string address, string countryIdentity, long fk_role, bool isActive)
    {
        this._id = id;
        this._name = name;
        this._surname = surname;
        this._address = address;
        this._countryIdentity = countryIdentity;
        this._fk_role = fk_role;
        this._isActive = isActive;
    }
}