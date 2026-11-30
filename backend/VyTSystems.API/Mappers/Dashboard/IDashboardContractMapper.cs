using VyTSystems.API.Contracts.Dashboard;
using VyTSystems.Application.Dashboard.ObtenerResumen;

namespace VyTSystems.API.Mappers.Dashboard;

public interface IDashboardContractMapper
{
    ObtenerDashboardQuery ToObtenerQuery(string? periodo);

    DashboardResponse ToResponse(DashboardResumenDto dto);
}
