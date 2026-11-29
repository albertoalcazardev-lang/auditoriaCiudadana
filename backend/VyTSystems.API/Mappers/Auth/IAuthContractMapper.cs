using VyTSystems.API.Contracts.Auth;
using VyTSystems.Application.Abstractions.Authentication;
using VyTSystems.Application.Auth.Login;

namespace VyTSystems.API.Mappers.Auth;

public interface IAuthContractMapper
{
    LoginCommand ToLoginCommand(LoginRequest request);

    SessionResponse ToSessionResponse(AuthenticatedSession session);
}
