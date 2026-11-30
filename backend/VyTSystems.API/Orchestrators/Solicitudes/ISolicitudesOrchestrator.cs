using VyTSystems.API.Contracts.Common;
using VyTSystems.API.Contracts.Solicitudes;
using VyTSystems.API.Contracts.Solicitudes.Detalle;
using VyTSystems.Application.Common.Results;

namespace VyTSystems.API.Orchestrators.Solicitudes;

public interface ISolicitudesOrchestrator
{
    Task<Result<ListadoSolicitudesResponse>> ListarAsync(
        ListarSolicitudesRequest? request,
        CancellationToken cancellationToken = default);

    Task<Result<SolicitudesCatalogosResponse>> ObtenerCatalogosAsync(
        CancellationToken cancellationToken = default);

    Task<Result<VersionedResponse<SolicitudDetalleResponse>>> ObtenerDetalleAsync(
        string? folio,
        CancellationToken cancellationToken = default);

    Task<Result<VersionedResponse<SolicitudEdicionResponse>>> ObtenerParaEdicionAsync(
        string? folio,
        CancellationToken cancellationToken = default);

    Task<Result<IdempotentCreationResponse<CrearSolicitudResponse>>> CrearAsync(
        CrearSolicitudRequest? request,
        string? idempotencyKey,
        CancellationToken cancellationToken = default);

    Task<Result<VersionedResponse<SolicitudEdicionResponse>>> ActualizarAsync(
        string? id,
        ActualizarSolicitudRequest? request,
        CancellationToken cancellationToken = default);

    Task<Result> EliminarAsync(
        string? id,
        CancellationToken cancellationToken = default);
}
