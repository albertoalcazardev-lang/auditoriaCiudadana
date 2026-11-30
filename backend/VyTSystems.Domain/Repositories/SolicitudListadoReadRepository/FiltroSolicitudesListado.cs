using VyTSystems.Domain.Enums;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Criterios normalizados y precalculados en C# para consultar solicitudes sin evaluación en memoria.
/// </summary>
public sealed record FiltroSolicitudesListado(
    DateOnly HoyMexico,
    string? FolioParcialNormalizado,
    DateOnly? FechaBusquedaExacta,
    DateOnly? FechaEntregaDesde,
    DateOnly? FechaEntregaHasta,
    DateOnly? FechaVencimientoDesde,
    DateOnly? FechaVencimientoHasta,
    bool SoloNoEntregadas,
    DateOnly? VencimientoEstrictoMenorQue,
    DateOnly? DiasVencimientoDesde,
    DateOnly? DiasVencimientoHasta,
    OrdenListadoSolicitudesCampo OrdenCampo,
    bool OrdenDescendente,
    int Page,
    int PageSize);
