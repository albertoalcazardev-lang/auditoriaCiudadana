namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Desenlace tipado de la consulta de detalle de una solicitud por folio normalizado.
/// </summary>
public sealed record LecturaSolicitudDetalleOutcome(
    LecturaSolicitudDetalleEstado Estado,
    SolicitudDetalleProyeccion? Solicitud = null)
{
    public static LecturaSolicitudDetalleOutcome Encontrada(SolicitudDetalleProyeccion solicitud) =>
        new(LecturaSolicitudDetalleEstado.Encontrada, solicitud);

    public static LecturaSolicitudDetalleOutcome NoEncontrada() =>
        new(LecturaSolicitudDetalleEstado.NoEncontrada);

    public static LecturaSolicitudDetalleOutcome PersistenciaNoDisponible() =>
        new(LecturaSolicitudDetalleEstado.PersistenciaNoDisponible);
}
