using FluentValidation;
using VyTSystems.API.Mappers.Dashboard;
using VyTSystems.API.Validators.Common;
using VyTSystems.Application.Common.Results;
using VyTSystems.Application.Common.Validation;
using VyTSystems.Application.Dashboard.ObtenerResumen;

namespace VyTSystems.API.Validators.Dashboard;

public sealed class DashboardValidator(
    IHttpContextAccessor httpContextAccessor,
    IQueryParameterValidator queryParameterValidator,
    IDashboardContractMapper mapper,
    IValidator<ObtenerDashboardQuery> queryValidator) : IDashboardValidator
{
    public Result<ObtenerDashboardQuery> ValidarObtener(string? periodo)
    {
        var query = httpContextAccessor.HttpContext?.Request.Query ?? QueryCollection.Empty;
        return ValidarObtener(periodo, query);
    }

    public Result<ObtenerDashboardQuery> ValidarObtener(string? periodo, IQueryCollection query)
    {
        if (!queryParameterValidator.TryReadSingle(
                query,
                "periodo",
                periodo,
                out var rawPeriodo,
                out var duplicateError,
                propertyNameOverride: nameof(ObtenerDashboardQuery.Periodo),
                duplicateMessageOverride: "El parámetro de periodo tiene un formato inválido o fue enviado múltiples veces."))
        {
            return Result.ValidationFailure<ObtenerDashboardQuery>([duplicateError!]);
        }

        var resolvedPeriodo = query.ContainsKey("periodo")
            ? (rawPeriodo ?? string.Empty)
            : (rawPeriodo ?? DashboardPeriodos.EsteMes);

        var dashboardQuery = mapper.ToObtenerQuery(resolvedPeriodo);
        var validationResult = queryValidator.Validate(dashboardQuery);

        return validationResult.IsValid
            ? Result.Success(dashboardQuery)
            : Result.ValidationFailure<ObtenerDashboardQuery>(validationResult.Errors.ToValidationErrors());
    }
}
