namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Solicitud no entregada cuyo vencimiento ocurre entre 1 y 7 días respecto a la fecha de referencia local.
/// </summary>
public sealed record DashboardProximoVencimientoDto(
    string Folio,
    string Asunto,
    DateOnly FechaVencimiento,
    int DiasRestantes);
