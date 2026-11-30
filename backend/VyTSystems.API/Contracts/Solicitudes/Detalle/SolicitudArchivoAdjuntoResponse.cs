namespace VyTSystems.API.Contracts.Solicitudes.Detalle;

public sealed record SolicitudArchivoAdjuntoResponse(
    string Id,
    string Tipo,
    string Nombre,
    long? TamanoBytes,
    string? TamanoTexto,
    DateTimeOffset? FechaCargaUtc,
    string? VerUrl,
    string? DescargarUrl);
