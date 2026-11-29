using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using VyTSystems.API.Contracts.Common;
using VyTSystems.Application.Auth.Login;
using VyTSystems.Application.Common.Results;

namespace VyTSystems.API.Extensions;

internal static class ResultActionResultExtensions
{
    public static IActionResult ToLoginActionResult(
        this ControllerBase controller,
        Result<LoginResult> result)
    {
        if (result.IsFailure)
        {
            return controller.ToFailureResult(result);
        }

        return result.Value switch
        {
            LoginResult.Authorized => controller.Ok(),
            LoginResult.Rejected => controller.Problem(
                statusCode: StatusCodes.Status401Unauthorized,
                title: "Usuario o contraseña incorrectos. Verifica tus datos e inténtalo de nuevo."),
            LoginResult.ServiceUnavailable => controller.Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "El servicio de autenticación no está disponible. Inténtalo de nuevo."),
            _ => throw new InvalidOperationException("Resultado de login no reconocido.")
        };
    }

    public static IActionResult ToActionResult<TResponse>(
        this ControllerBase controller,
        Result<TResponse> result) =>
        result.IsFailure
            ? controller.ToFailureResult(result)
            : controller.Ok(result.Value);

    public static IActionResult ToNoContentResult(
        this ControllerBase controller,
        Result result) =>
        result.IsFailure
            ? controller.ToFailureResult(result)
            : controller.NoContent();

    public static IActionResult ToActionResultWithETag<TResponse>(
        this ControllerBase controller,
        Result<VersionedResponse<TResponse>> result)
    {
        if (result.IsFailure)
        {
            return controller.ToFailureResult(result);
        }

        controller.Response.Headers.ETag = result.Value.ETag;
        return controller.Ok(result.Value.Body);
    }

    public static IActionResult ToCreatedOrOkResult<TResponse>(
        this ControllerBase controller,
        Result<IdempotentCreationResponse<TResponse>> result)
    {
        if (result.IsFailure)
        {
            return controller.ToFailureResult(result);
        }

        return result.Value.IsReplay
            ? controller.Ok(result.Value.Body)
            : controller.StatusCode(StatusCodes.Status201Created, result.Value.Body);
    }

    public static IActionResult ToFailureResult(this ControllerBase controller, Result result)
    {
        if (result.Error.Type == ErrorType.Validation)
        {
            var modelState = new ModelStateDictionary();
            foreach (var error in result.ValidationErrors)
            {
                var propertyName = JsonNamingPolicy.CamelCase.ConvertName(error.PropertyName);
                modelState.AddModelError(propertyName, error.ErrorMessage);
            }

            var validationProblem = controller.ProblemDetailsFactory.CreateValidationProblemDetails(
                controller.HttpContext,
                modelState,
                statusCode: StatusCodes.Status400BadRequest,
                title: "Revisa los campos indicados.",
                instance: controller.HttpContext.Request.Path);

            return controller.ValidationProblem(validationProblem);
        }

        if (result.Error.Type == ErrorType.Unauthorized)
        {
            return BuildProblemResult(
                controller,
                StatusCodes.Status401Unauthorized,
                "No autenticado",
                result.Error.Description,
                result.Error.Code);
        }

        if (result.Error.Type == ErrorType.Conflict)
        {
            return BuildProblemResult(
                controller,
                StatusCodes.Status409Conflict,
                "Conflicto en la operación",
                result.Error.Description,
                result.Error.Code);
        }

        if (result.Error.Type == ErrorType.PreconditionFailed)
        {
            return BuildProblemResult(
                controller,
                StatusCodes.Status412PreconditionFailed,
                "Precondición fallida",
                result.Error.Description,
                result.Error.Code);
        }

        if (result.Error.Type == ErrorType.PreconditionRequired)
        {
            return BuildProblemResult(
                controller,
                StatusCodes.Status428PreconditionRequired,
                "Precondición requerida",
                result.Error.Description,
                result.Error.Code);
        }

        if (result.Error.Type == ErrorType.NotFound)
        {
            return BuildProblemResult(
                controller,
                StatusCodes.Status404NotFound,
                "Recurso no encontrado",
                result.Error.Description,
                result.Error.Code);
        }

        if (result.Error.Type == ErrorType.Failure &&
            string.Equals(result.Error.Code, "Persistence.Unavailable", StringComparison.Ordinal))
        {
            return BuildProblemResult(
                controller,
                StatusCodes.Status503ServiceUnavailable,
                "Servicio no disponible",
                result.Error.Description,
                result.Error.Code);
        }

        return BuildProblemResult(
            controller,
            StatusCodes.Status500InternalServerError,
            "Error interno del servidor",
            "Ocurrió un error inesperado al procesar la solicitud.",
            "Server.UnexpectedError");
    }

    private static ObjectResult BuildProblemResult(
        ControllerBase controller,
        int statusCode,
        string title,
        string detail,
        string code)
    {
        var problem = controller.ProblemDetailsFactory.CreateProblemDetails(
            controller.HttpContext,
            statusCode: statusCode,
            title: title,
            detail: detail,
            instance: controller.HttpContext.Request.Path);
        problem.Type ??= statusCode == StatusCodes.Status428PreconditionRequired
            ? "https://tools.ietf.org/html/rfc6585#section-3"
            : "about:blank";
        problem.Extensions["code"] = code;

        return new ObjectResult(problem)
        {
            StatusCode = statusCode,
            ContentTypes = { "application/problem+json" }
        };
    }
}
