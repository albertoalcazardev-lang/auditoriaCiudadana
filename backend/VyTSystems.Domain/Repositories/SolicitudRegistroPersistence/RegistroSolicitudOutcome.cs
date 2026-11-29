using VyTSystems.Domain.Entities;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Desenlace tipado de la operación atómica de creación e idempotencia de solicitudes.
/// </summary>
public sealed record RegistroSolicitudOutcome(
    RegistroSolicitudEstado Estado,
    Solicitud? Solicitud = null)
{
    public static RegistroSolicitudOutcome Creada(Solicitud solicitud) =>
        new(RegistroSolicitudEstado.Creada, solicitud);

    public static RegistroSolicitudOutcome RecuperadaPorIdempotencia(Solicitud solicitud) =>
        new(RegistroSolicitudEstado.RecuperadaPorIdempotencia, solicitud);

    public static RegistroSolicitudOutcome IdempotenciaConflicto() =>
        new(RegistroSolicitudEstado.IdempotenciaConflicto);

    public static RegistroSolicitudOutcome IdempotenciaSolicitudEliminada() =>
        new(RegistroSolicitudEstado.IdempotenciaSolicitudEliminada);

    public static RegistroSolicitudOutcome FolioDuplicado() =>
        new(RegistroSolicitudEstado.FolioDuplicado);

    public static RegistroSolicitudOutcome AreaReceptoraInvalida() =>
        new(RegistroSolicitudEstado.AreaReceptoraInvalida);

    public static RegistroSolicitudOutcome PersistenciaNoDisponible() =>
        new(RegistroSolicitudEstado.PersistenciaNoDisponible);
}
