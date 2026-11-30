namespace VyTSystems.Application.Solicitudes.ObtenerDetalle;

/// <summary>
/// Indicadores explícitos de disponibilidad real de secciones aún no persistidas en la base de datos.
/// </summary>
public sealed record SolicitudDetalleDisponibilidadDto(
    bool Observaciones,
    bool EnlaceEvidencia,
    bool DetalleAcuse,
    bool Respuesta,
    bool Amparo,
    bool ArchivosAdjuntos)
{
    public static readonly SolicitudDetalleDisponibilidadDto SinFuentesSecundarias = new(
        Observaciones: false,
        EnlaceEvidencia: false,
        DetalleAcuse: false,
        Respuesta: false,
        Amparo: false,
        ArchivosAdjuntos: false);
}
