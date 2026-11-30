namespace VyTSystems.API.Contracts.Solicitudes.Detalle;

public sealed record SolicitudApelacionItemResponse(
    string Id,
    string Numero,
    DateOnly Fecha,
    string Estatus,
    string? Resolucion);
