using VyTSystems.API.Contracts.Auth;
using VyTSystems.Application.Auth.Login;
using VyTSystems.Application.Common.Results;

namespace VyTSystems.API.Orchestrators.Auth;

public interface IAuthOrchestrator
{
    CsrfTokenResponse EmitirCsrf();

    Task<Result<LoginResult>> LoginAsync(LoginRequest? request, CancellationToken cancellationToken = default);

    Task<Result<SessionResponse>> ObtenerSesionAsync(CancellationToken cancellationToken = default);

    Task<Result> CerrarSesionAsync(CancellationToken cancellationToken = default);
}
