using VyTSystems.Domain.Enums;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Estado operativo de la consulta paginada de solicitudes.
/// </summary>
public enum LecturaSolicitudesListadoEstado
{
    Consultado = 1,
    PersistenciaNoDisponible = 2
}
