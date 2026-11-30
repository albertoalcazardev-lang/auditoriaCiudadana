namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Desenlace tipado de la consulta de solo lectura del dashboard administrativo.
/// </summary>
public sealed record LecturaDashboardOutcome(
    LecturaDashboardEstado Estado,
    DatosLecturaDashboard? Datos = null)
{
    public static LecturaDashboardOutcome Completada(DatosLecturaDashboard datos) =>
        new(LecturaDashboardEstado.Completada, datos);

    public static LecturaDashboardOutcome PersistenciaNoDisponible() =>
        new(LecturaDashboardEstado.PersistenciaNoDisponible);
}
