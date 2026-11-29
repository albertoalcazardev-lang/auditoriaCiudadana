namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Rango inclusivo de fechas locales (Ciudad de México) aplicado sobre la fecha de entrega de las solicitudes.
/// </summary>
public sealed record RangoFechasDashboard(DateOnly FechaInicio, DateOnly FechaFin);
