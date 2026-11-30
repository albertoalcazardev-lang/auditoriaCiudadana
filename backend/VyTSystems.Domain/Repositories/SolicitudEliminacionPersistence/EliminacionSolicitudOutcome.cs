namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Desenlace tipado de la operación atómica de eliminación de solicitud y registro de tombstone de idempotencia.
/// </summary>
public sealed record EliminacionSolicitudOutcome(EliminacionSolicitudEstado Estado)
{
    public static EliminacionSolicitudOutcome Eliminada() =>
        new(EliminacionSolicitudEstado.Eliminada);

    public static EliminacionSolicitudOutcome NoEncontrada() =>
        new(EliminacionSolicitudEstado.NoEncontrada);

    public static EliminacionSolicitudOutcome PrecondicionFallida() =>
        new(EliminacionSolicitudEstado.PrecondicionFallida);

    public static EliminacionSolicitudOutcome ConflictoIntegridad() =>
        new(EliminacionSolicitudEstado.ConflictoIntegridad);

    public static EliminacionSolicitudOutcome PersistenciaNoDisponible() =>
        new(EliminacionSolicitudEstado.PersistenciaNoDisponible);
}
