using VyTSystems.Domain.Enums;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Desenlace tipado de la consulta paginada del listado de solicitudes.
/// </summary>
public sealed record LecturaSolicitudesListadoOutcome(
    LecturaSolicitudesListadoEstado Estado,
    IReadOnlyList<SolicitudListadoProyeccion> Items,
    int TotalItems)
{
    public static LecturaSolicitudesListadoOutcome Consultado(
        IReadOnlyList<SolicitudListadoProyeccion> items,
        int totalItems) =>
        new(LecturaSolicitudesListadoEstado.Consultado, items, totalItems);

    public static LecturaSolicitudesListadoOutcome PersistenciaNoDisponible() =>
        new(LecturaSolicitudesListadoEstado.PersistenciaNoDisponible, [], 0);
}
