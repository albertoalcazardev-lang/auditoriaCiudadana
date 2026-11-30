namespace VyTSystems.Application.Solicitudes.ObtenerDetalle;

/// <summary>
/// Proyección de datos de respuesta formal asociada a una solicitud cuando exista su fuente persistida.
/// </summary>
public sealed record SolicitudRespuestaDetalleDto(
    DateOnly? FechaRespuesta,
    string? Resumen,
    string? Responsable,
    string? Estatus);
