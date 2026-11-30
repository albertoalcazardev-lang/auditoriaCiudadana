namespace VyTSystems.API.Contracts.Solicitudes.Detalle;

public sealed record SolicitudHistorialEventoResponse(
    string Id,
    string Tipo,
    string Titulo,
    string Detalle,
    DateTimeOffset OcurridoEnUtc,
    string? Actor);
