using FluentValidation;
using VyTSystems.API.Contracts.Auth;
using VyTSystems.API.Mappers.Auth;
using VyTSystems.Application.Abstractions.Authentication;
using VyTSystems.Application.Auth.CerrarSesion;
using VyTSystems.Application.Auth.Login;
using VyTSystems.Application.Auth.ObtenerSesion;
using VyTSystems.Application.Common.Results;
using VyTSystems.Application.Common.Validation;

namespace VyTSystems.API.Validators.Auth;

public sealed class AuthValidator(
    IAuthenticatedSessionService sessions,
    IHttpContextAccessor httpContextAccessor,
    IAuthContractMapper mapper,
    IValidator<LoginCommand> loginValidator) : IAuthValidator
{
    private static readonly Error UnauthenticatedError = Error.Unauthorized(
        "Auth.Unauthenticated",
        "Debes iniciar sesión para acceder a este recurso.");

    public Result<LoginCommand> ValidarLogin(LoginRequest? request)
    {
        if (request is null)
        {
            return Result.ValidationFailure<LoginCommand>(
                [new ValidationError("Request", "Los datos de inicio de sesión son obligatorios.")]);
        }

        var command = mapper.ToLoginCommand(request);
        var validationResult = loginValidator.Validate(command);

        return validationResult.IsValid
            ? Result.Success(command)
            : Result.ValidationFailure<LoginCommand>(validationResult.Errors.ToValidationErrors());
    }

    public Result<ObtenerSesionQuery> ValidarObtenerSesion() =>
        sessions.GetCurrentSession() is null
            ? Result.Failure<ObtenerSesionQuery>(UnauthenticatedError)
            : Result.Success(new ObtenerSesionQuery());

    public Result<CerrarSesionCommand> ValidarCerrarSesion() =>
        httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true
            ? Result.Success(new CerrarSesionCommand())
            : Result.Failure<CerrarSesionCommand>(UnauthenticatedError);
}
