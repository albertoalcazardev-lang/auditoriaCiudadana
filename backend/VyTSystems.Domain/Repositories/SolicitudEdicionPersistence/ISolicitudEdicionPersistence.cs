using VyTSystems.Domain.Entities;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Contrato de persistencia atómica para editar solicitudes existentes con control de concurrencia optimista.
/// </summary>
public interface ISolicitudEdicionPersistence
{
    Task<EdicionSolicitudOutcome> EjecutarEdicionAsync(
        EdicionSolicitudPersistRequest request,
        Action<Solicitud> actualizarSolicitud,
        CancellationToken cancellationToken = default);
}
