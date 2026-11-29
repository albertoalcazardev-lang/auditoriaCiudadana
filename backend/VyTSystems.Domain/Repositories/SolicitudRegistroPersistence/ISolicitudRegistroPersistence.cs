using VyTSystems.Domain.Entities;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Contrato de persistencia atómica para registrar nuevas solicitudes con control de idempotencia y concurrencia.
/// </summary>
public interface ISolicitudRegistroPersistence
{
    Task<RegistroSolicitudOutcome> EjecutarCreacionAsync(
        RegistroSolicitudPersistRequest request,
        Func<string, Solicitud> construirSolicitud,
        CancellationToken cancellationToken = default);
}
