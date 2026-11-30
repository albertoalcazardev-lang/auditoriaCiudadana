namespace VyTSystems.Application.Solicitudes.ObtenerDetalle;

/// <summary>
/// Elemento de apelación asociado a un expediente de amparo de la solicitud.
/// </summary>
public sealed record SolicitudApelacionItemDto(
    string Id,
    string Numero,
    DateOnly Fecha,
    string Estatus,
    string? Resolucion);
