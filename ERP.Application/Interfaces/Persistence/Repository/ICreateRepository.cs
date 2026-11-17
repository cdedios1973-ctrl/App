using System;

namespace ERP.Application.Interfaces.Persistence;

/// <summary>
/// Esta interfaz define la creacion de base de datos de ejemplo.
/// </summary>
public interface ICreateRepository
{
    /// <summary>
    /// Crea la base de datos de Ejemplo.
    /// </summary>
    /// <returns>Devuelve true si se creo la base de datos correctamente; de lo contrario false.</returns>
    public bool SQLiteCreate();

}