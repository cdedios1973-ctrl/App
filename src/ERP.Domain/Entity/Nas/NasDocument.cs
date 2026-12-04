using System;

/// <summary>
/// POCO de 'NasDocument'.
/// </summary>
namespace ERP.Domain.Entity;

// TODO : Enlazar NAS + Tabla Db.
public sealed record class NasDocument
{
    public string Id { get; init; }
    public string EntityIdentification { get; init; }
    public string EntityType { get; init; }
    public string Name { get; init; }
    //public string Path { get; init; }
    public string DateUpdate { get; init; }
    public string Size { get; init; }
    public string Extension { get; init; }

    /// <summary>
    /// Inicializa una nueva instancia <see cref="NasDocument"/>.
    /// </summary>
    /// <param name="id">Id del documento</param>
    /// <param name="entityIdentification">Identificador de Entidad</param>
    /// <param name="entityType">Tipo de Entidad</param>
    /// <param name="name">Nombre del documento</param>
    /// <param name="dateUpdate">Fecha ultima modifiaccion del documento</param> 
    /// <param name="size">Tamaño del documento</param> 
    /// <param name="extension">Extension del documento</param> 
    public NasDocument(string id, string entityIdentification, string entityType, string name, string dateUpdate, string size, string extension) 
    {
        this.Id = id;
        this.EntityIdentification = entityIdentification;
        this.EntityType = entityType;
        this.Name = name;
        this.DateUpdate = dateUpdate;
        this.Size = size;
        this.Extension = extension;
    }
}