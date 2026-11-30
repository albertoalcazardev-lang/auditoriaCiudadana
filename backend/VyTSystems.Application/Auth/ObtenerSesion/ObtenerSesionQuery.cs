using MediatR;
using VyTSystems.Application.Abstractions.Authentication;

namespace VyTSystems.Application.Auth.ObtenerSesion;

public sealed record ObtenerSesionQuery : IRequest<AuthenticatedSession?>;
