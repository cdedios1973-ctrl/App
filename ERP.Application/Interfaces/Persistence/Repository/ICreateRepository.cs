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
    /// <param name="fullPath">Ruta cmpleta incluido el nombre del archivo con extension</param>
    /// <returns>Devuelve true si se creo la base de datos correctamente; de lo contrario false.</returns>
    public bool SQLiteCreate(string fullPath);

}