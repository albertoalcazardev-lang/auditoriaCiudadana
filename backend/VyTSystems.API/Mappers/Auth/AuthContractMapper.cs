using VyTSystems.API.Contracts.Auth;
using VyTSystems.Application.Abstractions.Authentication;
using VyTSystems.Application.Auth.Login;

namespace VyTSystems.API.Mappers.Auth;

public sealed class AuthContractMapper : IAuthContractMapper
{
    public LoginCommand ToLoginCommand(LoginRequest request) =>
        new()
        {
            Identifier = request.Identifier ?? string.Empty,
            Password = request.Password ?? string.Empty,
            RememberSession = request.RememberSession,
            RequestedAccess = request.RequestedAccess
        };

    public SessionResponse ToSessionResponse(AuthenticatedSession session) =>
        new(session.UserId, session.UserName, session.Roles);
}
