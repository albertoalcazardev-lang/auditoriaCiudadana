namespace VyTSystems.Application.Solicitudes.ObtenerDetalle;

/// <summary>
/// Evento trazable y verificado del historial de una solicitud sin exponer identificadores internos de usuario.
/// </summary>
public sealed record SolicitudHistorialEventoDto(
    string Id,
    string Tipo,
    string Titulo,
    string Detalle,
    DateTimeOffset OcurridoEnUtc,
    string? Actor);
