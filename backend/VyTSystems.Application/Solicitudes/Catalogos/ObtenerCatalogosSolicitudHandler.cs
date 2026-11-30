using MapsterMapper;
using MediatR;
using VyTSystems.Application.Common.Results;
using VyTSystems.Application.Solicitudes.Common;
using VyTSystems.Domain.Enums;
using VyTSystems.Domain.Repositories;

namespace VyTSystems.Application.Solicitudes.Catalogos;

/// <summary>
/// Handler que recupera áreas receptoras activas desde persistencia y construye los catálogos permitidos de enumeración.
/// </summary>
public sealed class ObtenerCatalogosSolicitudHandler(
    IAreaReceptoraReadRepository areaReceptoraReadRepository,
    IMapper mapper)
    : IRequestHandler<ObtenerCatalogosSolicitudQuery, Result<SolicitudesCatalogosDto>>
{
    private static readonly IReadOnlyList<CatalogoOpcionDto> MediosEntregaOpciones =
    [
        new(nameof(MedioEntrega.Digital), SolicitudCatalogoLabels.ObtenerNombre(MedioEntrega.Digital)),
        new(nameof(MedioEntrega.Impreso), SolicitudCatalogoLabels.ObtenerNombre(MedioEntrega.Impreso)),
        new(nameof(MedioEntrega.PortalWeb), SolicitudCatalogoLabels.ObtenerNombre(MedioEntrega.PortalWeb)),
        new(nameof(MedioEntrega.CorreoElectronico), SolicitudCatalogoLabels.ObtenerNombre(MedioEntrega.CorreoElectronico))
    ];

    private static readonly IReadOnlyList<CatalogoOpcionDto> EstatusEntregaOpciones =
    [
        new(nameof(EstatusEntrega.EnProceso), SolicitudCatalogoLabels.ObtenerNombre(EstatusEntrega.EnProceso)),
        new(nameof(EstatusEntrega.Entregada), SolicitudCatalogoLabels.ObtenerNombre(EstatusEntrega.Entregada))
    ];

    private static readonly IReadOnlyList<CatalogoOpcionDto> TiposSolicitudOpciones =
    [
        new(nameof(TipoSolicitud.Informacion), SolicitudCatalogoLabels.ObtenerNombre(TipoSolicitud.Informacion)),
        new(nameof(TipoSolicitud.Aclaracion), SolicitudCatalogoLabels.ObtenerNombre(TipoSolicitud.Aclaracion)),
        new(nameof(TipoSolicitud.Otro), SolicitudCatalogoLabels.ObtenerNombre(TipoSolicitud.Otro))
    ];

    private static readonly IReadOnlyList<CatalogoOpcionDto> TiposEvidenciaOpciones =
    [
        new(nameof(TipoEvidencia.Carpeta), SolicitudCatalogoLabels.ObtenerNombre(TipoEvidencia.Carpeta)),
        new(nameof(TipoEvidencia.Link), SolicitudCatalogoLabels.ObtenerNombre(TipoEvidencia.Link))
    ];

    private static readonly IReadOnlyList<CatalogoOpcionDto> TiposAcuseOpciones =
    [
        new(nameof(TipoAcuse.Sello), SolicitudCatalogoLabels.ObtenerNombre(TipoAcuse.Sello)),
        new(nameof(TipoAcuse.Folio), SolicitudCatalogoLabels.ObtenerNombre(TipoAcuse.Folio)),
        new(nameof(TipoAcuse.Electronico), SolicitudCatalogoLabels.ObtenerNombre(TipoAcuse.Electronico)),
        new(nameof(TipoAcuse.NoAplica), SolicitudCatalogoLabels.ObtenerNombre(TipoAcuse.NoAplica))
    ];

    public async Task<Result<SolicitudesCatalogosDto>> Handle(
        ObtenerCatalogosSolicitudQuery request,
        CancellationToken cancellationToken)
    {
        var lectura = await areaReceptoraReadRepository.ListarActivasAsync(cancellationToken);
        if (!lectura.Disponible)
        {
            return Result.Failure<SolicitudesCatalogosDto>(Error.Failure(
                "Persistence.Unavailable",
                "No fue posible completar la operación por indisponibilidad temporal del servicio de datos. Inténtalo de nuevo."));
        }

        var areas = lectura.Areas
            .Select(mapper.Map<AreaReceptoraCatalogoDto>)
            .ToArray();

        return Result.Success(new SolicitudesCatalogosDto(
            areas,
            MediosEntregaOpciones,
            EstatusEntregaOpciones,
            TiposSolicitudOpciones,
            TiposEvidenciaOpciones,
            TiposAcuseOpciones));
    }
}
