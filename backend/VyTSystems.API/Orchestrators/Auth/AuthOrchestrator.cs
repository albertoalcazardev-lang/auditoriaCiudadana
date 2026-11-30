using MediatR;
using VyTSystems.API.Contracts.Auth;
using VyTSystems.API.Extensions;
using VyTSystems.API.Mappers.Auth;
using VyTSystems.API.Services.Authentication;
using VyTSystems.API.Validators.Auth;
using VyTSystems.Application.Auth.Login;
using VyTSystems.Application.Common.Results;

namespace VyTSystems.API.Orchestrators.Auth;

public sealed class AuthOrchestrator(
    ISender sender,
    ICsrfTokenService csrfTokenService,
    IAuthValidator validator,
    IAuthContractMapper mapper) : IAuthOrchestrator
{
    private static readonly Error UnauthenticatedError = Error.Unauthorized(
        "Auth.Unauthenticated",
        "Debes iniciar sesión para acceder a este recurso.");

    public CsrfTokenResponse EmitirCsrf() =>
        csrfTokenService.EmitirToken();

    public async Task<Result<LoginResult>> LoginAsync(
        LoginRequest? request,
        CancellationToken cancellationToken = default)
    {
        var validation = validator.ValidarLogin(request);
        if (validation.IsFailure)
        {
            return validation.PropagateFailure<LoginResult>();
        }

        var result = await sender.Send(validation.Value, cancellationToken);
        return Result.Success(result);
    }

    public async Task<Result<SessionResponse>> ObtenerSesionAsync(CancellationToken cancellationToken = default)
    {
        var validation = validator.ValidarObtenerSesion();
        if (validation.IsFailure)
        {
            return validation.PropagateFailure<SessionResponse>();
        }

        var session = await sender.Send(validation.Value, cancellationToken);
        return session is null
            ? Result.Failure<SessionResponse>(UnauthenticatedError)
            : Result.Success(mapper.ToSessionResponse(session));
    }

    public async Task<Result> CerrarSesionAsync(CancellationToken cancellationToken = default)
    {
        var validation = validator.ValidarCerrarSesion();
        if (validation.IsFailure)
        {
            return validation.PropagateFailure();
        }

        await sender.Send(validation.Value, cancellationToken);
        return Result.Success();
    }
}
