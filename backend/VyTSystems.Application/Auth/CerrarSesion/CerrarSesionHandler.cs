using MediatR;
using VyTSystems.Application.Abstractions.Authentication;

namespace VyTSystems.Application.Auth.CerrarSesion;

public sealed class CerrarSesionHandler(IAuthenticatedSessionService sessions) : IRequestHandler<CerrarSesionCommand>
{
    public Task Handle(CerrarSesionCommand request, CancellationToken cancellationToken) =>
        sessions.SignOutAsync();
}
