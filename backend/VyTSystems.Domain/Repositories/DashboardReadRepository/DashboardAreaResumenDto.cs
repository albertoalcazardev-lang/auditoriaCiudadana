namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Conteo agregado de solicitudes por área receptora dentro del periodo consultado.
/// </summary>
public sealed record DashboardAreaResumenDto(string Area, int Cantidad);
