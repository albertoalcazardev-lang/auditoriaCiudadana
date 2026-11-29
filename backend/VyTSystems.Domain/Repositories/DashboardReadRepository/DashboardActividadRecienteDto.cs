namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Evento verificable de actividad reciente basado en registros reales de solicitudes.
/// </summary>
public sealed record DashboardActividadRecienteDto(
    string Tipo,
    string Descripcion,
    string Folio,
    DateTime OcurridoEnUtc);
