using System;

/// <summary>
/// DTO de la tabla maestra 'Task' (Vista).
/// </summary>
namespace ERP.Application.Modules.Tasks;

// TODO: Cambiar a [JsonSerializable] cuando se migren los serializadores
//[Serializable()]
public sealed record class TaskDto
{
    public long Id { get; init; }
    public string Name { get; init; }
    public string Observation { get; init; }

    /// <summary>
    /// Inicializa una nueva instancia <see cref="TaskDto"/>.
    /// </summary>
    /// <param name="id">Task.Id (PK)</param>
    /// <param name="name">Task.Name</param>
    /// <param name="observation">Task.Observation</param>
    public TaskDto(long id, string name, string observation)
    { 
        this.Id = id;
        this.Name = name;
        this.Observation = observation;
    }
}