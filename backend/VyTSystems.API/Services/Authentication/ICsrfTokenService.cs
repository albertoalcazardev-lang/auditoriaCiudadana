using VyTSystems.API.Contracts.Auth;

namespace VyTSystems.API.Services.Authentication;

public interface ICsrfTokenService
{
    CsrfTokenResponse EmitirToken();
}
