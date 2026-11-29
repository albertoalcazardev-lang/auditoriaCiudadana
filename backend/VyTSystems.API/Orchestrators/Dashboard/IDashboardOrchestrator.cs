using VyTSystems.API.Contracts.Dashboard;
using VyTSystems.Application.Common.Results;

namespace VyTSystems.API.Orchestrators.Dashboard;

public interface IDashboardOrchestrator
{
    Task<Result<DashboardResponse>> ObtenerAsync(string? periodo, CancellationToken cancellationToken = default);
}
