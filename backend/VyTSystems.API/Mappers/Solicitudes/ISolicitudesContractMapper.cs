using VyTSystems.API.Contracts.Common;
using VyTSystems.API.Contracts.Solicitudes;
using VyTSystems.API.Contracts.Solicitudes.Detalle;
using VyTSystems.Application.Solicitudes.Catalogos;
using VyTSystems.Application.Solicitudes.Crear;
using VyTSystems.Application.Solicitudes.Editar;
using VyTSystems.Application.Solicitudes.Eliminar;
using VyTSystems.Application.Solicitudes.Listar;
using VyTSystems.Application.Solicitudes.ObtenerDetalle;
using VyTSystems.Application.Solicitudes.ObtenerParaEdicion;

namespace VyTSystems.API.Mappers.Solicitudes;

public interface ISolicitudesContractMapper
{
    CrearSolicitudCommand ToCrearCommand(
        CrearSolicitudRequest request,
        string usuarioId,
        string? idempotencyKey);

    EditarSolicitudCommand ToEditarCommand(
        ActualizarSolicitudRequest request,
        string usuarioId,
        string? solicitudId,
        string? versionConcurrencia);

    EliminarSolicitudCommand ToEliminarCommand(
        string usuarioId,
        string? solicitudId,
        string? versionConcurrencia);

    ObtenerDetalleSolicitudQuery ToObtenerDetalleQuery(string? folio);

    ObtenerSolicitudParaEdicionQuery ToObtenerParaEdicionQuery(string? folio);

    SolicitudesCatalogosResponse ToCatalogosResponse(SolicitudesCatalogosDto dto);

    ListadoSolicitudesResponse ToListadoResponse(ListarSolicitudesResult result);

    IdempotentCreationResponse<CrearSolicitudResponse> ToCreacionResponse(CrearSolicitudResult result);

    VersionedResponse<SolicitudDetalleResponse> ToDetalleVersionedResponse(ObtenerDetalleSolicitudResult result);

    VersionedResponse<SolicitudEdicionResponse> ToEdicionVersionedResponse(ObtenerSolicitudParaEdicionResult result);

    VersionedResponse<SolicitudEdicionResponse> ToEdicionVersionedResponse(EditarSolicitudResult result);
}
