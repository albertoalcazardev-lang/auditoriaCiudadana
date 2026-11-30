namespace VyTSystems.API.Contracts.Solicitudes.Detalle;

public sealed record SolicitudDetalleDisponibilidadResponse(
    bool Observaciones,
    bool EnlaceEvidencia,
    bool DetalleAcuse,
    bool Respuesta,
    bool Amparo,
    bool ArchivosAdjuntos);
