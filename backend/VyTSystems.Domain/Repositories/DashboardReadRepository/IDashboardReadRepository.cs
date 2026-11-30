namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Contrato de solo lectura para obtener las métricas y listados resumidos del dashboard administrativo.
/// </summary>
public interface IDashboardReadRepository
{
    Task<LecturaDashboardOutcome> ObtenerResumenAsync(
        ConsultaDashboardParametros parametros,
        CancellationToken cancellationToken = default);
}
