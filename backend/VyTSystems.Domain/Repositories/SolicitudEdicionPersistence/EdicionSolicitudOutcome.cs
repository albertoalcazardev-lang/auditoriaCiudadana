using VyTSystems.Domain.Entities;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Desenlace tipado de la actualización atómica de una solicitud y rotación de su versión de concurrencia.
/// </summary>
public sealed record EdicionSolicitudOutcome(
    EdicionSolicitudEstado Estado,
    Solicitud? Solicitud = null,
    string? VersionConcurrenciaActual = null)
{
    public static EdicionSolicitudOutcome Actualizada(Solicitud solicitud, string versionConcurrenciaActual) =>
        new(EdicionSolicitudEstado.Actualizada, solicitud, versionConcurrenciaActual);

    public static EdicionSolicitudOutcome NoEncontrada() =>
        new(EdicionSolicitudEstado.NoEncontrada);

    public static EdicionSolicitudOutcome ConflictoConcurrencia() =>
        new(EdicionSolicitudEstado.ConflictoConcurrencia);

    public static EdicionSolicitudOutcome AreaReceptoraInvalida() =>
        new(EdicionSolicitudEstado.AreaReceptoraInvalida);

    public static EdicionSolicitudOutcome PersistenciaNoDisponible() =>
        new(EdicionSolicitudEstado.PersistenciaNoDisponible);
}
