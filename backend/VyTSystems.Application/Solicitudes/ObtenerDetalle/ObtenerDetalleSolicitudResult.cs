namespace VyTSystems.Application.Solicitudes.ObtenerDetalle;

/// <summary>
/// Resultado del detalle administrativo de una solicitud junto con su versión de concurrencia actual.
/// </summary>
public sealed record ObtenerDetalleSolicitudResult(
    SolicitudDetalleDto Solicitud,
    string VersionConcurrencia);
