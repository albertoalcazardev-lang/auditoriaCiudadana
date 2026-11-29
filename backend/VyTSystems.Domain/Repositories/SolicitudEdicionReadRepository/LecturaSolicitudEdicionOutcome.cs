using VyTSystems.Domain.Entities;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Desenlace tipado de la consulta por folio normalizado junto con la versión de concurrencia vigente.
/// </summary>
public sealed record LecturaSolicitudEdicionOutcome(
    LecturaSolicitudEdicionEstado Estado,
    Solicitud? Solicitud = null,
    string? VersionConcurrencia = null)
{
    public static LecturaSolicitudEdicionOutcome Encontrada(Solicitud solicitud, string versionConcurrencia) =>
        new(LecturaSolicitudEdicionEstado.Encontrada, solicitud, versionConcurrencia);

    public static LecturaSolicitudEdicionOutcome NoEncontrada() =>
        new(LecturaSolicitudEdicionEstado.NoEncontrada);

    public static LecturaSolicitudEdicionOutcome PersistenciaNoDisponible() =>
        new(LecturaSolicitudEdicionEstado.PersistenciaNoDisponible);
}
