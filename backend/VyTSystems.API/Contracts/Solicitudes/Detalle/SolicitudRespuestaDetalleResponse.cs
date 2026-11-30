namespace VyTSystems.API.Contracts.Solicitudes.Detalle;

public sealed record SolicitudRespuestaDetalleResponse(
    DateOnly? FechaRespuesta,
    string? Resumen,
    string? Responsable,
    string? Estatus);
