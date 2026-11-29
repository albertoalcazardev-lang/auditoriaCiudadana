using MediatR;
using VyTSystems.API.Contracts.Dashboard;
using VyTSystems.API.Extensions;
using VyTSystems.API.Mappers.Dashboard;
using VyTSystems.API.Validators.Dashboard;
using VyTSystems.Application.Common.Results;

namespace VyTSystems.API.Orchestrators.Dashboard;

public sealed class DashboardOrchestrator(
    ISender sender,
    IDashboardValidator validator,
    IDashboardContractMapper mapper) : IDashboardOrchestrator
{
    public async Task<Result<DashboardResponse>> ObtenerAsync(
        string? periodo,
        CancellationToken cancellationToken = default)
    {
        var validation = validator.ValidarObtener(periodo);
        if (validation.IsFailure)
        {
            return validation.PropagateFailure<DashboardResponse>();
        }

        var result = await sender.Send(validation.Value, cancellationToken);
        return result.MapTo(mapper.ToResponse);
    }
}
