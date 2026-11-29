using VyTSystems.Application.Common.Results;
using VyTSystems.Application.Dashboard.ObtenerResumen;

namespace VyTSystems.API.Validators.Dashboard;

public interface IDashboardValidator
{
    Result<ObtenerDashboardQuery> ValidarObtener(string? periodo);

    Result<ObtenerDashboardQuery> ValidarObtener(string? periodo, IQueryCollection query);
}
