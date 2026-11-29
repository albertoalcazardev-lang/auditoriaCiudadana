namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Parámetros ya normalizados por la capa Application para ejecutar la consulta consistente del dashboard.
/// </summary>
public sealed record ConsultaDashboardParametros(
    DateOnly HoyMexico,
    RangoFechasDashboard? RangoActual,
    RangoFechasDashboard? RangoAnterior);
