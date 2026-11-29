using VyTSystems.Domain.Enums;

namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Proyección estricta de lectura para filas del listado de solicitudes (sin auditoría interna ni claves de idempotencia).
/// </summary>
public sealed record SolicitudListadoProyeccion(
    Guid Id,
    string Folio,
    string Asunto,
    string AreaReceptoraNombre,
    MedioEntrega MedioEntrega,
    EstatusEntrega EstatusEntrega,
    DateOnly FechaEntrega,
    DateOnly FechaVencimiento,
    string VersionConcurrencia);
