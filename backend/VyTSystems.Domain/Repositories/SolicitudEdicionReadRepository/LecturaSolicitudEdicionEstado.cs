using VyTSystems.Domain.Entities;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Estado operativo de la búsqueda de una solicitud para su precarga en modo edición.
/// </summary>
public enum LecturaSolicitudEdicionEstado
{
    Encontrada = 1,
    NoEncontrada = 2,
    PersistenciaNoDisponible = 3
}
