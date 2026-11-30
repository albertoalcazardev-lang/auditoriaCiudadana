using System.Globalization;
using MediatR;
using VyTSystems.Application.Common.Results;
using VyTSystems.Application.Solicitudes.Common;
using VyTSystems.Domain.Entities;
using VyTSystems.Domain.Repositories;

namespace VyTSystems.Application.Solicitudes.ObtenerDetalle;

/// <summary>
/// Handler CQRS encargado de recuperar y proyectar el detalle administrativo de una solicitud por su folio normalizado.
/// </summary>
public sealed class ObtenerDetalleSolicitudHandler(
    ISolicitudDetalleReadRepository readRepository,
    TimeProvider timeProvider)
    : IRequestHandler<ObtenerDetalleSolicitudQuery, Result<ObtenerDetalleSolicitudResult>>
{
    public async Task<Result<ObtenerDetalleSolicitudResult>> Handle(
        ObtenerDetalleSolicitudQuery request,
        CancellationToken cancellationToken)
    {
        var folioNormalizado = Solicitud.NormalizarFolio(request.Folio!);
        var outcome = await readRepository.ObtenerPorFolioNormalizadoAsync(folioNormalizado, cancellationToken);

        if (outcome.Estado == LecturaSolicitudDetalleEstado.NoEncontrada)
        {
            return Result.Failure<ObtenerDetalleSolicitudResult>(
                Error.NotFound("Solicitud.NoEncontrada", "No se encontró ninguna solicitud con el folio indicado."));
        }

        if (outcome.Estado != LecturaSolicitudDetalleEstado.Encontrada || outcome.Solicitud is null)
        {
            return Result.Failure<ObtenerDetalleSolicitudResult>(
                Error.Failure(
                    "Persistence.Unavailable",
                    "No fue posible completar la operación por indisponibilidad temporal del servicio de datos. Inténtalo de nuevo."));
        }

        var proyeccion = outcome.Solicitud;
        var (_, hoyMexico) = SolicitudZonaHoraria.ObtenerAhoraYHoyMexico(timeProvider);

        var diasRestantes = Solicitud.CalcularDiasRestantes(proyeccion.FechaVencimiento, hoyMexico);
        var estatusEfectivo = Solicitud.ObtenerEstatusEfectivo(
            proyeccion.EstatusEntrega,
            proyeccion.FechaVencimiento,
            hoyMexico);

        var creadoEnUtc = new DateTimeOffset(
            DateTime.SpecifyKind(proyeccion.CreadoEnUtc, DateTimeKind.Utc),
            TimeSpan.Zero);

        var detalleRegistro = string.Create(
            CultureInfo.InvariantCulture,
            $"Entrega documental declarada: {proyeccion.FechaEntrega:dd/MM/yyyy} {proyeccion.HoraEntrega:HH:mm}");

        IReadOnlyList<SolicitudHistorialEventoDto> historial =
        [
            new SolicitudHistorialEventoDto(
                Id: "registro-solicitud",
                Tipo: "Registrado",
                Titulo: "Solicitud registrada",
                Detalle: detalleRegistro,
                OcurridoEnUtc: creadoEnUtc,
                Actor: null)
        ];

        var dto = new SolicitudDetalleDto(
            Id: proyeccion.Id,
            Folio: proyeccion.Folio,
            EsFolioAutomatico: proyeccion.EsFolioAutomatico,
            Asunto: proyeccion.Asunto,
            AreaReceptoraId: proyeccion.AreaReceptoraId,
            AreaReceptora: proyeccion.AreaReceptoraNombre,
            MedioEntrega: proyeccion.MedioEntrega.ToString(),
            MedioEntregaNombre: SolicitudCatalogoLabels.ObtenerNombre(proyeccion.MedioEntrega),
            EstatusEntrega: proyeccion.EstatusEntrega.ToString(),
            EstatusEntregaNombre: SolicitudCatalogoLabels.ObtenerNombre(proyeccion.EstatusEntrega),
            EstatusEfectivo: estatusEfectivo.ToString(),
            EstatusEfectivoNombre: SolicitudCatalogoLabels.ObtenerNombre(estatusEfectivo),
            TipoSolicitud: proyeccion.TipoSolicitud.ToString(),
            TipoSolicitudNombre: SolicitudCatalogoLabels.ObtenerNombre(proyeccion.TipoSolicitud),
            TipoEvidencia: proyeccion.TipoEvidencia.ToString(),
            TipoEvidenciaNombre: SolicitudCatalogoLabels.ObtenerNombre(proyeccion.TipoEvidencia),
            TieneAcuse: proyeccion.TieneAcuse,
            TipoAcuse: proyeccion.TipoAcuse.ToString(),
            TipoAcuseNombre: SolicitudCatalogoLabels.ObtenerNombre(proyeccion.TipoAcuse),
            FechaEntrega: proyeccion.FechaEntrega,
            HoraEntrega: proyeccion.HoraEntrega,
            FechaVencimiento: proyeccion.FechaVencimiento,
            DiasRestantes: diasRestantes,
            CreadoEnUtc: creadoEnUtc,
            Disponibilidad: SolicitudDetalleDisponibilidadDto.SinFuentesSecundarias,
            Observaciones: null,
            EnlaceEvidencia: null,
            ArchivoAcuseNombre: null,
            ArchivoAcuseUrl: null,
            FechaAcuse: null,
            Respuesta: null,
            Historial: historial,
            Amparo: null,
            ArchivosAdjuntos: []);

        return Result.Success(new ObtenerDetalleSolicitudResult(dto, proyeccion.VersionConcurrencia));
    }
}
