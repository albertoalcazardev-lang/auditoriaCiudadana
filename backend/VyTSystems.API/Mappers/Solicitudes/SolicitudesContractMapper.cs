using System.Globalization;
using VyTSystems.API.Contracts.Common;
using VyTSystems.API.Contracts.Solicitudes;
using VyTSystems.API.Contracts.Solicitudes.Detalle;
using VyTSystems.Application.Solicitudes.Catalogos;
using VyTSystems.Application.Solicitudes.Common;
using VyTSystems.Application.Solicitudes.Crear;
using VyTSystems.Application.Solicitudes.Editar;
using VyTSystems.Application.Solicitudes.Eliminar;
using VyTSystems.Application.Solicitudes.Listar;
using VyTSystems.Application.Solicitudes.ObtenerDetalle;
using VyTSystems.Application.Solicitudes.ObtenerParaEdicion;

namespace VyTSystems.API.Mappers.Solicitudes;

public sealed class SolicitudesContractMapper : ISolicitudesContractMapper
{
    public CrearSolicitudCommand ToCrearCommand(
        CrearSolicitudRequest request,
        string usuarioId,
        string? idempotencyKey) =>
        new(
            usuarioId,
            idempotencyKey,
            request.GenerarFolioAutomatico,
            request.Folio,
            request.FechaEntrega,
            request.HoraEntrega,
            request.AreaReceptoraId,
            request.Asunto,
            request.MedioEntrega,
            request.EstatusEntrega,
            request.TipoSolicitud,
            request.TipoEvidencia,
            request.TieneAcuse,
            request.TipoAcuse,
            request.FechaVencimiento);

    public EditarSolicitudCommand ToEditarCommand(
        ActualizarSolicitudRequest request,
        string usuarioId,
        string? solicitudId,
        string? versionConcurrencia) =>
        new(
            usuarioId,
            solicitudId,
            versionConcurrencia,
            request.FechaEntrega,
            request.HoraEntrega,
            request.AreaReceptoraId,
            request.Asunto,
            request.MedioEntrega,
            request.EstatusEntrega,
            request.TipoSolicitud,
            request.TipoEvidencia,
            request.TieneAcuse,
            request.TipoAcuse,
            request.FechaVencimiento);

    public EliminarSolicitudCommand ToEliminarCommand(
        string usuarioId,
        string? solicitudId,
        string? versionConcurrencia) =>
        new(
            usuarioId,
            solicitudId,
            versionConcurrencia);

    public ObtenerDetalleSolicitudQuery ToObtenerDetalleQuery(string? folio) =>
        new(folio);

    public ObtenerSolicitudParaEdicionQuery ToObtenerParaEdicionQuery(string? folio) =>
        new(folio);

    public SolicitudesCatalogosResponse ToCatalogosResponse(SolicitudesCatalogosDto dto) =>
        new(
            dto.AreasReceptoras
                .Select(a => new AreaReceptoraResponse(a.Id.ToString(), a.Nombre))
                .ToArray(),
            MapearOpciones(dto.MediosEntrega),
            MapearOpciones(dto.EstatusEntrega),
            MapearOpciones(dto.TiposSolicitud),
            MapearOpciones(dto.TiposEvidencia),
            MapearOpciones(dto.TiposAcuse));

    public ListadoSolicitudesResponse ToListadoResponse(ListarSolicitudesResult result) =>
        new(
            result.Items
                .Select(dto => new SolicitudListadoItemResponse(
                    dto.Id.ToString(),
                    dto.Folio,
                    dto.Asunto,
                    dto.AreaReceptora,
                    dto.MedioEntrega,
                    dto.EstatusEfectivo,
                    dto.FechaEntrega,
                    dto.FechaVencimiento,
                    dto.DiasRestantes,
                    FormatStrongETag(dto.VersionConcurrencia)))
                .ToArray(),
            result.Page,
            result.PageSize,
            result.TotalItems,
            result.TotalPages);

    public IdempotentCreationResponse<CrearSolicitudResponse> ToCreacionResponse(CrearSolicitudResult result) =>
        new(
            new CrearSolicitudResponse(
                result.Solicitud.Id.ToString(),
                result.Solicitud.Folio,
                result.Solicitud.FechaVencimiento,
                result.Solicitud.DiasRestantes,
                result.Solicitud.Estatus),
            result.FueRecuperadaPorIdempotencia);

    public VersionedResponse<SolicitudDetalleResponse> ToDetalleVersionedResponse(
        ObtenerDetalleSolicitudResult result)
    {
        var strongETag = FormatStrongETag(result.VersionConcurrencia);
        return new VersionedResponse<SolicitudDetalleResponse>(
            MapearDetalleResponse(result.Solicitud, strongETag),
            strongETag);
    }

    public VersionedResponse<SolicitudEdicionResponse> ToEdicionVersionedResponse(
        ObtenerSolicitudParaEdicionResult result) =>
        new(
            MapearEdicionResponse(result.Solicitud),
            FormatStrongETag(result.VersionConcurrencia));

    public VersionedResponse<SolicitudEdicionResponse> ToEdicionVersionedResponse(
        EditarSolicitudResult result) =>
        new(
            MapearEdicionResponse(result.Solicitud),
            FormatStrongETag(result.VersionConcurrencia));

    private static SolicitudDetalleResponse MapearDetalleResponse(
        SolicitudDetalleDto dto,
        string strongETag) =>
        new(
            dto.Id.ToString(),
            dto.Folio,
            dto.EsFolioAutomatico,
            dto.Asunto,
            dto.AreaReceptoraId.ToString(),
            dto.AreaReceptora,
            dto.MedioEntrega,
            dto.MedioEntregaNombre,
            dto.EstatusEntrega,
            dto.EstatusEntregaNombre,
            dto.EstatusEfectivo,
            dto.EstatusEfectivoNombre,
            dto.TipoSolicitud,
            dto.TipoSolicitudNombre,
            dto.TipoEvidencia,
            dto.TipoEvidenciaNombre,
            dto.TieneAcuse,
            dto.TipoAcuse,
            dto.TipoAcuseNombre,
            dto.FechaEntrega,
            dto.HoraEntrega.ToString("HH:mm", CultureInfo.InvariantCulture),
            dto.FechaVencimiento,
            dto.DiasRestantes,
            dto.CreadoEnUtc,
            strongETag,
            new SolicitudDetalleDisponibilidadResponse(
                dto.Disponibilidad.Observaciones,
                dto.Disponibilidad.EnlaceEvidencia,
                dto.Disponibilidad.DetalleAcuse,
                dto.Disponibilidad.Respuesta,
                dto.Disponibilidad.Amparo,
                dto.Disponibilidad.ArchivosAdjuntos),
            dto.Observaciones,
            dto.EnlaceEvidencia,
            dto.ArchivoAcuseNombre,
            dto.ArchivoAcuseUrl,
            dto.FechaAcuse,
            dto.Respuesta is null
                ? null
                : new SolicitudRespuestaDetalleResponse(
                    dto.Respuesta.FechaRespuesta,
                    dto.Respuesta.Resumen,
                    dto.Respuesta.Responsable,
                    dto.Respuesta.Estatus),
            dto.Historial
                .Select(h => new SolicitudHistorialEventoResponse(
                    h.Id,
                    h.Tipo,
                    h.Titulo,
                    h.Detalle,
                    h.OcurridoEnUtc,
                    h.Actor))
                .ToArray(),
            dto.Amparo is null
                ? null
                : new SolicitudAmparoDetalleResponse(
                    dto.Amparo.Numero,
                    dto.Amparo.FechaPresentacion,
                    dto.Amparo.Autoridad,
                    dto.Amparo.Estatus,
                    dto.Amparo.Observaciones,
                    dto.Amparo.Apelaciones
                        .Select(a => new SolicitudApelacionItemResponse(
                            a.Id,
                            a.Numero,
                            a.Fecha,
                            a.Estatus,
                            a.Resolucion))
                        .ToArray()),
            dto.ArchivosAdjuntos
                .Select(a => new SolicitudArchivoAdjuntoResponse(
                    a.Id,
                    a.Tipo,
                    a.Nombre,
                    a.TamanoBytes,
                    a.TamanoTexto,
                    a.FechaCargaUtc,
                    a.VerUrl,
                    a.DescargarUrl))
                .ToArray());

    private static SolicitudEdicionResponse MapearEdicionResponse(SolicitudEdicionDto dto) =>
        new(
            dto.Id.ToString(),
            dto.Folio,
            dto.FechaEntrega,
            dto.HoraEntrega.ToString("HH:mm", CultureInfo.InvariantCulture),
            dto.AreaReceptoraId.ToString(),
            dto.Asunto,
            dto.MedioEntrega,
            dto.EstatusEntrega,
            dto.TipoSolicitud,
            dto.TipoEvidencia,
            dto.TieneAcuse,
            dto.TipoAcuse,
            dto.FechaVencimiento,
            dto.DiasRestantes,
            dto.EstatusEfectivo);

    private static string FormatStrongETag(string versionConcurrencia) =>
        $"\"{versionConcurrencia}\"";

    private static IReadOnlyList<CatalogoOpcionResponse> MapearOpciones(
        IReadOnlyList<CatalogoOpcionDto> opciones) =>
        opciones.Select(o => new CatalogoOpcionResponse(o.Codigo, o.Nombre)).ToArray();
}
