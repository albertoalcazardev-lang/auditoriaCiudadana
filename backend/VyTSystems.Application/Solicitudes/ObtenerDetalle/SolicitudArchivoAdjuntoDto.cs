namespace VyTSystems.Application.Solicitudes.ObtenerDetalle;

/// <summary>
/// Proyección de un archivo adjunto vinculado a la solicitud cuando exista almacenamiento documental.
/// </summary>
public sealed record SolicitudArchivoAdjuntoDto(
    string Id,
    string Tipo,
    string Nombre,
    long? TamanoBytes,
    string? TamanoTexto,
    DateTimeOffset? FechaCargaUtc,
    string? VerUrl,
    string? DescargarUrl);
