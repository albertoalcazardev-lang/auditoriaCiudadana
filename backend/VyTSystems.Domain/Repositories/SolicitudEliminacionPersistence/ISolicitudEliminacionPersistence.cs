namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Contrato de persistencia atómica para eliminar físicamente solicitudes preservando concurrencia optimista e idempotencia histórica.
/// </summary>
public interface ISolicitudEliminacionPersistence
{
    Task<EliminacionSolicitudOutcome> EjecutarEliminacionAsync(
        EliminacionSolicitudPersistRequest request,
        CancellationToken cancellationToken = default);
}
