namespace VyTSystems.Application.Solicitudes.ObtenerDetalle;

/// <summary>
/// Proyección de seguimiento jurídico de amparo y sus apelaciones asociadas a una solicitud.
/// </summary>
public sealed record SolicitudAmparoDetalleDto(
    string Numero,
    DateOnly FechaPresentacion,
    string Autoridad,
    string Estatus,
    string? Observaciones,
    IReadOnlyList<SolicitudApelacionItemDto> Apelaciones);
