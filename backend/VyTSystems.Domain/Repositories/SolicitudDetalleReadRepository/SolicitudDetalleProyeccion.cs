using VyTSystems.Domain.Enums;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Proyección estricta de lectura para el detalle administrativo de una solicitud (sin usuario creador ni claves de idempotencia).
/// </summary>
public sealed record SolicitudDetalleProyeccion(
    Guid Id,
    string Folio,
    bool EsFolioAutomatico,
    DateOnly FechaEntrega,
    TimeOnly HoraEntrega,
    Guid AreaReceptoraId,
    string AreaReceptoraNombre,
    string Asunto,
    MedioEntrega MedioEntrega,
    EstatusEntrega EstatusEntrega,
    TipoSolicitud TipoSolicitud,
    TipoEvidencia TipoEvidencia,
    bool TieneAcuse,
    TipoAcuse TipoAcuse,
    DateOnly FechaVencimiento,
    DateTime CreadoEnUtc,
    string VersionConcurrencia);
