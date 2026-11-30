namespace VyTSystems.API.Contracts.Solicitudes.Detalle;

public sealed record SolicitudAmparoDetalleResponse(
    string Numero,
    DateOnly FechaPresentacion,
    string Autoridad,
    string Estatus,
    string? Observaciones,
    IReadOnlyList<SolicitudApelacionItemResponse> Apelaciones);
