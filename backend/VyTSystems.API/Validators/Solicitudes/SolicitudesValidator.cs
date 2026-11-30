using FluentValidation;
using Microsoft.Extensions.Primitives;
using VyTSystems.API.Contracts.Solicitudes;
using VyTSystems.API.Mappers.Solicitudes;
using VyTSystems.API.Validators.Common;
using VyTSystems.Application.Abstractions.Authentication;
using VyTSystems.Application.Common.Results;
using VyTSystems.Application.Common.Validation;
using VyTSystems.Application.Solicitudes.Crear;
using VyTSystems.Application.Solicitudes.Editar;
using VyTSystems.Application.Solicitudes.Eliminar;
using VyTSystems.Application.Solicitudes.Listar;
using VyTSystems.Application.Solicitudes.ObtenerDetalle;
using VyTSystems.Application.Solicitudes.ObtenerParaEdicion;

namespace VyTSystems.API.Validators.Solicitudes;

public sealed class SolicitudesValidator(
    IHttpContextAccessor httpContextAccessor,
    IAuthenticatedSessionService sessions,
    IQueryParameterValidator queryParameterValidator,
    IIfMatchHeaderValidator ifMatchHeaderValidator,
    IIdempotencyHeaderValidator idempotencyHeaderValidator,
    ISolicitudesContractMapper mapper,
    IValidator<ListarSolicitudesQuery> listarValidator,
    IValidator<ObtenerDetalleSolicitudQuery> obtenerDetalleValidator,
    IValidator<ObtenerSolicitudParaEdicionQuery> obtenerEdicionValidator,
    IValidator<CrearSolicitudCommand> crearValidator,
    IValidator<EditarSolicitudCommand> editarValidator,
    IValidator<EliminarSolicitudCommand> eliminarValidator) : ISolicitudesValidator
{
    private static readonly Error UnauthenticatedError = Error.Unauthorized(
        "Auth.Unauthenticated",
        "Debes iniciar sesión para acceder a este recurso.");

    private static readonly Error VersionRequeridaError = Error.PreconditionRequired(
        "Solicitud.VersionRequerida",
        "El encabezado If-Match con la versión vigente de la solicitud es obligatorio para eliminarla.");

    public Result<ListarSolicitudesQuery> ValidarListar(ListarSolicitudesRequest? request) =>
        ValidarListar(request, httpContextAccessor.HttpContext?.Request.Query ?? QueryCollection.Empty);

    public Result<ListarSolicitudesQuery> ValidarListar(
        ListarSolicitudesRequest? request,
        IQueryCollection query)
    {
        List<ValidationError> errors = [];
        HashSet<string> duplicatedKeys = new(StringComparer.OrdinalIgnoreCase);

        var listarQuery = new ListarSolicitudesQuery(
            queryParameterValidator.ReadSingleRecordingError(
                query,
                "q",
                request?.Q,
                errors,
                duplicatedKeys,
                "El parámetro de búsqueda no puede contener caracteres de control ni enviarse duplicado."),
            queryParameterValidator.ReadSingleRecordingError(query, "ent_d", request?.EntD, errors, duplicatedKeys),
            queryParameterValidator.ReadSingleRecordingError(query, "ent_h", request?.EntH, errors, duplicatedKeys),
            queryParameterValidator.ReadSingleRecordingError(query, "ven_d", request?.VenD, errors, duplicatedKeys),
            queryParameterValidator.ReadSingleRecordingError(query, "ven_h", request?.VenH, errors, duplicatedKeys),
            queryParameterValidator.ReadSingleRecordingError(query, "dias", request?.Dias, errors, duplicatedKeys),
            queryParameterValidator.ReadSingleRecordingError(query, "dias_min", request?.DiasMin, errors, duplicatedKeys),
            queryParameterValidator.ReadSingleRecordingError(query, "dias_max", request?.DiasMax, errors, duplicatedKeys),
            queryParameterValidator.ReadSingleRecordingError(query, "sort", request?.Sort, errors, duplicatedKeys),
            queryParameterValidator.ReadSingleRecordingError(query, "dir", request?.Dir, errors, duplicatedKeys),
            queryParameterValidator.ReadSingleRecordingError(query, "page", request?.Page, errors, duplicatedKeys),
            queryParameterValidator.ReadSingleRecordingError(query, "size", request?.Size, errors, duplicatedKeys));

        var validationResult = listarValidator.Validate(listarQuery);
        var hasDuplicatedCustomLimit = duplicatedKeys.Contains("dias_min") || duplicatedKeys.Contains("dias_max");

        foreach (var failure in validationResult.Errors)
        {
            if (duplicatedKeys.Contains(failure.PropertyName))
            {
                continue;
            }

            if (hasDuplicatedCustomLimit &&
                string.Equals(failure.PropertyName, "dias", StringComparison.OrdinalIgnoreCase) &&
                listarQuery.DiasMin is null &&
                listarQuery.DiasMax is null)
            {
                continue;
            }

            errors.Add(new ValidationError(failure.PropertyName, failure.ErrorMessage));
        }

        return errors.Count > 0
            ? Result.ValidationFailure<ListarSolicitudesQuery>(errors)
            : Result.Success(listarQuery);
    }

    public Result<ObtenerDetalleSolicitudQuery> ValidarObtenerDetalle(string? folio) =>
        ValidarObtenerDetalle(folio, httpContextAccessor.HttpContext?.Request.Query ?? QueryCollection.Empty);

    public Result<ObtenerDetalleSolicitudQuery> ValidarObtenerDetalle(
        string? folio,
        IQueryCollection query)
    {
        if (!queryParameterValidator.TryReadSingle(
                query,
                "folio",
                folio,
                out var resolvedFolio,
                out var duplicateError,
                propertyNameOverride: nameof(ObtenerDetalleSolicitudQuery.Folio)))
        {
            return Result.ValidationFailure<ObtenerDetalleSolicitudQuery>([duplicateError!]);
        }

        var detalleQuery = mapper.ToObtenerDetalleQuery(resolvedFolio);
        var validationResult = obtenerDetalleValidator.Validate(detalleQuery);

        return validationResult.IsValid
            ? Result.Success(detalleQuery)
            : Result.ValidationFailure<ObtenerDetalleSolicitudQuery>(validationResult.Errors.ToValidationErrors());
    }

    public Result<ObtenerSolicitudParaEdicionQuery> ValidarObtenerParaEdicion(string? folio) =>
        ValidarObtenerParaEdicion(folio, httpContextAccessor.HttpContext?.Request.Query ?? QueryCollection.Empty);

    public Result<ObtenerSolicitudParaEdicionQuery> ValidarObtenerParaEdicion(
        string? folio,
        IQueryCollection query)
    {
        if (!queryParameterValidator.TryReadSingle(
                query,
                "folio",
                folio,
                out var resolvedFolio,
                out var duplicateError,
                propertyNameOverride: nameof(ObtenerSolicitudParaEdicionQuery.Folio)))
        {
            return Result.ValidationFailure<ObtenerSolicitudParaEdicionQuery>([duplicateError!]);
        }

        var edicionQuery = mapper.ToObtenerParaEdicionQuery(resolvedFolio);
        var validationResult = obtenerEdicionValidator.Validate(edicionQuery);

        return validationResult.IsValid
            ? Result.Success(edicionQuery)
            : Result.ValidationFailure<ObtenerSolicitudParaEdicionQuery>(validationResult.Errors.ToValidationErrors());
    }

    public Result<CrearSolicitudCommand> ValidarCrear(
        CrearSolicitudRequest? request,
        string? idempotencyKey) =>
        ValidarCrear(
            request,
            idempotencyKey,
            httpContextAccessor.HttpContext?.Request.Headers ?? new HeaderDictionary());

    public Result<CrearSolicitudCommand> ValidarCrear(
        CrearSolicitudRequest? request,
        string? idempotencyKey,
        IHeaderDictionary headers)
    {
        var session = sessions.GetCurrentSession();
        if (session is null)
        {
            return Result.Failure<CrearSolicitudCommand>(UnauthenticatedError);
        }

        if (request is null)
        {
            return Result.ValidationFailure<CrearSolicitudCommand>([
                new ValidationError("Request", "El cuerpo de la solicitud es obligatorio.")
            ]);
        }

        List<ValidationError> errors = [];
        var hasHeaderError = !idempotencyHeaderValidator.TryResolveSingle(
            headers,
            idempotencyKey,
            out var resolvedKey,
            out var headerError);

        if (hasHeaderError)
        {
            errors.Add(headerError!);
        }

        var command = mapper.ToCrearCommand(request, session.UserId, resolvedKey);
        var validationResult = crearValidator.Validate(command);

        foreach (var failure in validationResult.Errors)
        {
            if (hasHeaderError &&
                string.Equals(failure.PropertyName, nameof(CrearSolicitudCommand.IdempotencyKey), StringComparison.Ordinal))
            {
                continue;
            }

            errors.Add(new ValidationError(failure.PropertyName, failure.ErrorMessage));
        }

        return errors.Count > 0
            ? Result.ValidationFailure<CrearSolicitudCommand>(errors)
            : Result.Success(command);
    }

    public Result<EditarSolicitudCommand> ValidarActualizar(
        string? id,
        ActualizarSolicitudRequest? request) =>
        ValidarActualizar(
            id,
            request,
            httpContextAccessor.HttpContext?.Request.Headers.IfMatch ?? StringValues.Empty);

    public Result<EditarSolicitudCommand> ValidarActualizar(
        string? id,
        ActualizarSolicitudRequest? request,
        StringValues ifMatchHeaders)
    {
        var session = sessions.GetCurrentSession();
        if (session is null)
        {
            return Result.Failure<EditarSolicitudCommand>(UnauthenticatedError);
        }

        if (request is null)
        {
            return Result.ValidationFailure<EditarSolicitudCommand>([
                new ValidationError("Request", "El cuerpo de la solicitud es obligatorio.")
            ]);
        }

        List<ValidationError> errors = [];
        var ifMatchResult = ifMatchHeaderValidator.Inspect(ifMatchHeaders);

        if (ifMatchResult.Status == IfMatchHeaderStatus.Missing)
        {
            errors.Add(new ValidationError(
                "IfMatch",
                "El encabezado If-Match con la versión de la solicitud es obligatorio."));
        }
        else if (ifMatchResult.Status == IfMatchHeaderStatus.Malformed)
        {
            errors.Add(new ValidationError(
                "IfMatch",
                "El encabezado If-Match debe contener un ETag fuerte válido."));
        }

        var command = mapper.ToEditarCommand(request, session.UserId, id, ifMatchResult.Version);
        var validationResult = editarValidator.Validate(command);

        foreach (var failure in validationResult.Errors)
        {
            if (ifMatchResult.Status != IfMatchHeaderStatus.Valid &&
                string.Equals(failure.PropertyName, "IfMatch", StringComparison.Ordinal))
            {
                continue;
            }

            errors.Add(new ValidationError(failure.PropertyName, failure.ErrorMessage));
        }

        return errors.Count > 0
            ? Result.ValidationFailure<EditarSolicitudCommand>(errors)
            : Result.Success(command);
    }

    public Result<EliminarSolicitudCommand> ValidarEliminar(string? id) =>
        ValidarEliminar(
            id,
            httpContextAccessor.HttpContext?.Request.Headers.IfMatch ?? StringValues.Empty);

    public Result<EliminarSolicitudCommand> ValidarEliminar(
        string? id,
        StringValues ifMatchHeaders)
    {
        var session = sessions.GetCurrentSession();
        if (session is null)
        {
            return Result.Failure<EliminarSolicitudCommand>(UnauthenticatedError);
        }

        List<ValidationError> errors = [];
        var ifMatchResult = ifMatchHeaderValidator.Inspect(ifMatchHeaders);

        if (ifMatchResult.Status == IfMatchHeaderStatus.Malformed)
        {
            errors.Add(new ValidationError(
                "IfMatch",
                "El encabezado If-Match debe contener un ETag fuerte válido."));
        }

        var command = mapper.ToEliminarCommand(session.UserId, id, ifMatchResult.Version);
        var validationResult = eliminarValidator.Validate(command);

        foreach (var failure in validationResult.Errors)
        {
            if (ifMatchResult.Status == IfMatchHeaderStatus.Malformed &&
                string.Equals(failure.PropertyName, "IfMatch", StringComparison.Ordinal))
            {
                continue;
            }

            errors.Add(new ValidationError(failure.PropertyName, failure.ErrorMessage));
        }

        if (errors.Count > 0)
        {
            return Result.ValidationFailure<EliminarSolicitudCommand>(errors);
        }

        if (ifMatchResult.Status == IfMatchHeaderStatus.Missing)
        {
            return Result.Failure<EliminarSolicitudCommand>(VersionRequeridaError);
        }

        return Result.Success(command);
    }
}
