using MediatR;
using VyTSystems.Application.Abstractions.Authentication;

namespace VyTSystems.Application.Auth.ObtenerSesion;

public sealed class ObtenerSesionHandler(IAuthenticatedSessionService sessions) : IRequestHandler<ObtenerSesionQuery, AuthenticatedSession?>
{
    public Task<AuthenticatedSession?> Handle(ObtenerSesionQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(sessions.GetCurrentSession());
}
