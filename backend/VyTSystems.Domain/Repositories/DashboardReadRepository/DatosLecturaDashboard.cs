namespace VyTSystems.Domain.Repositories;

/// <summary>
/// Datos proyectados y reconciliados del dashboard administrativo obtenidos bajo una misma lectura consistente.
/// </summary>
public sealed record DatosLecturaDashboard(
    int Total,
    int EnProceso,
    int Entregadas,
    int Vencidas,
    int ProximasAVencer,
    int? TotalPeriodoAnterior,
    IReadOnlyList<DashboardAreaResumenDto> PorArea,
    IReadOnlyList<DashboardProximoVencimientoDto> ProximosVencimientos,
    IReadOnlyList<DashboardActividadRecienteDto> ActividadReciente);
